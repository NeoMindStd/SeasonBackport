using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using SPTushonka.SeasonBackport.Povodyr;
using UnityEngine;
using Random = UnityEngine.Random;

internal sealed class PovadyrSuiteRelease(PovadyrSuiteDirector director)
{
    private const int DEFAULT_MAX_PHANTOMS = 4;
    private const int DEFAULT_MAX_FOLLOWERS = 2;
    private const int DEFAULT_SPAWN_REQUEST_COUNT = 4;
    private const float CHECK_INTERVAL_SEC = 1f;
    private const float NO_RELEASE_RETRY_SEC = 3f;
    private const int PHANTOM_EXTRA_CAP = 4;
    private const int FOLLOWER_RESPAWN_MAX_ALIVE = 2;
    private const int FOLLOWER_RESPAWN_BATCH = 2;
    private const float PHANTOM_SPAWN_PENDING_SEC = 30f;
    private const float WaveTime = 61f;

    private int _maxPhantoms = DEFAULT_MAX_PHANTOMS;
    private int _maxFollowers = DEFAULT_MAX_FOLLOWERS;
    private int _spawnRequestCount = DEFAULT_SPAWN_REQUEST_COUNT;
    private int _initialPhantomCount;
    private int _initialFollowerCount;
    private int _followersRespawned;
    private int _phantomPendingTarget;
    private float _phantomPendingUntil;
    private float _nextCheckAt;
    private float _lastReleaseAt = float.NegativeInfinity;
    private float _reserveSpawnBlockUntil;

    public void OnStageChanged()
    {
        ApplyStageCapsFromPlace();
        _nextCheckAt = 0f;
    }

    public void TickMaintain()
    {
        var phantoms = director.GetPhantoms();
        var followers = director.GetHelpers();
        CaptureInitialCounts(phantoms.Count, followers.Count);
        if (Time.time < _nextCheckAt)
        {
            return;
        }

        var interval = director.ReleaseSettings.ReleaseIntervalSec;
        if (Time.time < _lastReleaseAt + interval)
        {
            _nextCheckAt = Mathf.Max(Time.time + CHECK_INTERVAL_SEC, _lastReleaseAt + interval);
            return;
        }

        var needsPhantom = phantoms.FindAll(phantom => !phantom.IsWaiting).Count < _maxPhantoms;
        var needsFollower = director.BossAlive && followers.FindAll(follower => !follower.IsAvailableForRelease).Count < _maxFollowers;
        if (!needsPhantom && !needsFollower)
        {
            _nextCheckAt = Time.time + NO_RELEASE_RETRY_SEC;
            return;
        }

        var stage = director.FindStage();
        if (stage == null)
        {
            _nextCheckAt = Time.time + CHECK_INTERVAL_SEC;
            return;
        }

        var isPhantomNext = needsPhantom && (!needsFollower || Random.value >= BossPovadyrStableSettings.FollowerReleaseChance);
        if (isPhantomNext ? TryReleaseOnePhantom(phantoms, stage) : TryReleaseOneFollower(followers, stage))
        {
            _lastReleaseAt = Time.time;
            _nextCheckAt = Time.time + Mathf.Max(CHECK_INTERVAL_SEC, interval);
            return;
        }

        _nextCheckAt = Time.time + NO_RELEASE_RETRY_SEC;
        if (isPhantomNext)
        {
            TryRequestPhantomSpawn();
        }
        else
        {
            TryRequestFollowerSpawn(followers.Count);
        }
    }

    private static bool TryReleaseOnePhantom(List<FollowerPovadyrPhantomLayersStrategy> phantoms, PovadyrStage stage)
    {
        foreach (var phantom in phantoms)
        {
            if (!phantom.IsWaiting)
            {
                continue;
            }

            phantom.MarkReleaseAttempt();
            if (phantom.EnterFight(stage))
            {
                return true;
            }
        }

        return false;
    }

    private static bool TryReleaseOneFollower(List<FollowerPovadyrLayersStrategy> followers, PovadyrStage stage)
    {
        return followers.Exists(follower => follower.TryReleaseAsHelper(stage));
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
        var stage = director.LastStage;
        _maxPhantoms = stage?.MaxPhantoms ?? DEFAULT_MAX_PHANTOMS;
        _maxFollowers = stage?.MaxFollowers ?? DEFAULT_MAX_FOLLOWERS;
        _spawnRequestCount = Math.Max(1, stage?.SpawnRequestCount ?? DEFAULT_SPAWN_REQUEST_COUNT);
    }

    private void CaptureInitialCounts(int phantoms, int followers)
    {
        if (_initialPhantomCount == 0)
        {
            _initialPhantomCount = phantoms;
        }

        if (_initialFollowerCount == 0)
        {
            _initialFollowerCount = followers;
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

    private void TryRequestFollowerSpawn(int alive)
    {
        if (alive >= _initialFollowerCount || alive > FOLLOWER_RESPAWN_MAX_ALIVE)
        {
            return;
        }

        var stage = director.LastStage;
        var left = BossPovadyrStableSettings.MaxFollowerRespawns - _followersRespawned;
        var count = Math.Min(FOLLOWER_RESPAWN_BATCH, Math.Min(left, stage?.FollowerRespawnsLeft ?? int.MaxValue));
        if (count > 0 && TryRequestSpawn(PovodyrRoles.Follower, count))
        {
            _followersRespawned += count;
            stage?.AddFollowersRespawned(count);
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
