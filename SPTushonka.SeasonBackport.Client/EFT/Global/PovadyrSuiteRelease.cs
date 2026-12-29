using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using SPTushonka.SeasonBackport.Povodyr;
using SPTushonka.SeasonBackport.Povodyr.Suite;
using UnityEngine;
using Random = UnityEngine.Random;

internal sealed class PovadyrSuiteRelease(PovadyrSuiteDirector director)
{
    private const int DEFAULT_SPAWN_REQUEST_COUNT = 4;
    private const float CHECK_INTERVAL_SEC = 1f;
    private const float NO_RELEASE_RETRY_SEC = 3f;
    private const int PHANTOM_EXTRA_CAP = 4;
    private const int FOLLOWER_RESPAWN_MAX_ALIVE = 2;
    private const int FOLLOWER_RESPAWN_BATCH = 2;
    private const float PHANTOM_SPAWN_PENDING_SEC = 30f;
    private const float WaveTime = 61f;

    private readonly Dictionary<PovadyrStage, float> _stageLastReleaseAt = [];
    private readonly Dictionary<PovadyrStage, float> _stageNextCheckAt = [];
    private readonly Dictionary<SuiteBot, PovadyrStage> _botStage = [];
    private int _spawnRequestCount = DEFAULT_SPAWN_REQUEST_COUNT;
    private int _initialPhantomCount;
    private int _initialFollowerCount;
    private int _followersRespawned;
    private int _phantomPendingTarget;
    private float _phantomPendingUntil;
    private float _nextCheckAt;
    private float _reserveSpawnBlockUntil;

    public void OnStageActivated()
    {
        ApplyStageCapsFromPlace();
        _nextCheckAt = 0f;
    }

    public void TickMaintain()
    {
        CaptureInitialCounts();
        if (Time.time < _nextCheckAt)
        {
            return;
        }

        _nextCheckAt = Time.time + CHECK_INTERVAL_SEC;
        foreach (var stage in director.ActiveStages)
        {
            if (stage.HasEnemies)
            {
                TickStage(stage);
            }
        }
    }

    private void TickStage(PovadyrStage stage)
    {
        if (Time.time < _stageNextCheckAt.GetValueOrDefault(stage))
        {
            return;
        }

        var interval = director.ReleaseSettings.ReleaseIntervalSec;
        var nextReleaseAt = _stageLastReleaseAt.GetValueOrDefault(stage, float.NegativeInfinity) + interval;
        if (Time.time < nextReleaseAt)
        {
            _stageNextCheckAt[stage] = nextReleaseAt;
            return;
        }

        var needsPhantom = CountFightingPhantoms(stage) < stage.MaxPhantoms;
        var needsFollower = director.BossAlive && CountFightingFollowers(stage) < stage.MaxFollowers;
        if (!needsPhantom && !needsFollower)
        {
            _stageNextCheckAt[stage] = Time.time + NO_RELEASE_RETRY_SEC;
            return;
        }

        var isPhantomNext = needsPhantom && (!needsFollower || Random.value >= BossPovadyrStableSettings.FollowerReleaseChance);
        if (isPhantomNext ? TryReleaseOnePhantom(stage) : TryReleaseOneFollower(stage))
        {
            _stageLastReleaseAt[stage] = Time.time;
            _stageNextCheckAt[stage] = Time.time + Mathf.Max(CHECK_INTERVAL_SEC, interval);
            return;
        }

        _stageNextCheckAt[stage] = Time.time + NO_RELEASE_RETRY_SEC;
        if (isPhantomNext)
        {
            TryRequestPhantomSpawn();
        }
        else
        {
            TryRequestFollowerSpawn(stage);
        }
    }

    private int CountFightingPhantoms(PovadyrStage stage)
    {
        var count = 0;
        foreach (var member in director.Members)
        {
            if (
                member is FollowerPovadyrPhantomLayersStrategy { IsActive: true, IsWaiting: false }
                && _botStage.GetValueOrDefault(member) == stage
            )
            {
                count++;
            }
        }

        return count;
    }

    private int CountFightingFollowers(PovadyrStage stage)
    {
        var count = 0;
        foreach (var member in director.Members)
        {
            if (
                member is FollowerPovadyrLayersStrategy { IsActive: true, IsAvailableForRelease: false }
                && _botStage.GetValueOrDefault(member) == stage
            )
            {
                count++;
            }
        }

        return count;
    }

    private bool TryReleaseOnePhantom(PovadyrStage stage)
    {
        foreach (var member in director.Members)
        {
            if (member is not FollowerPovadyrPhantomLayersStrategy { IsActive: true, IsWaiting: true } phantom)
            {
                continue;
            }

            phantom.MarkReleaseAttempt();
            if (phantom.EnterFight(stage))
            {
                _botStage[phantom] = stage;
                return true;
            }
        }

        return false;
    }

    private bool TryReleaseOneFollower(PovadyrStage stage)
    {
        foreach (var member in director.Members)
        {
            if (member is FollowerPovadyrLayersStrategy { IsActive: true } follower && follower.TryReleaseAsHelper(stage))
            {
                _botStage[follower] = stage;
                return true;
            }
        }

        return false;
    }

    private static int CountAlivePhantomsOnMap()
    {
        var count = 0;
        foreach (var player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
        {
            if (player.IsAI && player.Profile.Info.Settings.Role == PovodyrRoles.Phantom)
            {
                count++;
            }
        }

        return count;
    }

    private void ApplyStageCapsFromPlace()
    {
        _spawnRequestCount = DEFAULT_SPAWN_REQUEST_COUNT;
        foreach (var stage in director.ActiveStages)
        {
            _spawnRequestCount = Math.Max(_spawnRequestCount, stage.SpawnRequestCount);
        }
    }

    private void CaptureInitialCounts()
    {
        if (_initialPhantomCount == 0)
        {
            _initialPhantomCount = director.CountActive<FollowerPovadyrPhantomLayersStrategy>();
        }

        if (_initialFollowerCount == 0)
        {
            _initialFollowerCount = director.CountActive<FollowerPovadyrLayersStrategy>();
        }
    }

    private void TryRequestPhantomSpawn()
    {
        var alive = CountAlivePhantomsOnMap();
        if (Time.time < _phantomPendingUntil)
        {
            alive = Math.Max(alive, _phantomPendingTarget);
        }

        var count = Math.Min(_spawnRequestCount, _initialPhantomCount + PHANTOM_EXTRA_CAP - alive);
        if (alive < _initialPhantomCount && TryRequestSpawn(PovodyrRoles.Phantom, count))
        {
            _phantomPendingTarget = alive + count;
            _phantomPendingUntil = Time.time + PHANTOM_SPAWN_PENDING_SEC;
        }
    }

    private void TryRequestFollowerSpawn(PovadyrStage stage)
    {
        var alive = director.CountActive<FollowerPovadyrLayersStrategy>();
        if (alive >= _initialFollowerCount || alive > FOLLOWER_RESPAWN_MAX_ALIVE)
        {
            return;
        }

        var left = BossPovadyrStableSettings.MaxFollowerRespawns - _followersRespawned;
        var count = Math.Min(FOLLOWER_RESPAWN_BATCH, Math.Min(left, stage.FollowerRespawnsLeft));
        if (count > 0 && TryRequestSpawn(PovodyrRoles.Follower, count))
        {
            _followersRespawned += count;
            stage.AddFollowersRespawned(count);
        }
    }

    private bool TryRequestSpawn(WildSpawnType role, int count)
    {
        if (Time.time < _reserveSpawnBlockUntil)
        {
            return false;
        }

        _reserveSpawnBlockUntil = Time.time + BossPovadyrStableSettings.SpawnRequestCooldownSec;
        var wave = new SpawnWave
        {
            BotsCount = count,
            Difficulty = BotDifficulty.normal,
            SpawnAreaName = director.Group.BotZone.NameZone,
            Time = WaveTime,
            WildSpawnType = role,
            Side = EPlayerSide.Savage,
            WithCheckMinMax = false,
        };
        Singleton<IBotGame>.Instance.BotsController.BotSpawner.ActivateBotsByWave(wave);
        return true;
    }
}
