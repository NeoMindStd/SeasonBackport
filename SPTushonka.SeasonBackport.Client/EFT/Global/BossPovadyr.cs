using System;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using SPTushonka.SeasonBackport.Povodyr.Suite;
using UnityEngine;
using UnityEngine.AI;
using Random = UnityEngine.Random;

internal sealed class BossPovadyr
{
    private const float ENGAGE_POINT_RETRY_SEC = 3f;
    private const float GRENADE_REQUEST_COOLDOWN_SEC = 14f;
    private const float GRENADE_REQUEST_RETRY_SEC = 7f;
    private const float GRENADE_TARGET_NEAR_ENEMY_RADIUS = 4f;
    private const float GRENADE_DOOR_NEAR_ENEMY_DIST = 8f;
    private const float GRENADE_MAX_THROW_FROM_BOSS_DIST = 10f;
    private const float GRENADE_DOOR_CHANCE = 0.35f;
    private const float GrenadeSampleDistance = 2f;
    private const float HIDE_UNSEEN_RADIUS = 40f;
    private const float HIDE_UNSEEN_RETRY_SEC = 0.5f;
    private const float RUN_TO_COVER_SEEN_CHECK_SEC = 0.7f;
    private const float RUN_TO_COVER_BLOCK_SEC = 5f;
    private const float LEAVE_GRENADE_PREWARM_SEC = 1f;
    private const float LEAVE_GRENADE_MIN_TELEPORT_DIST = 3f;

    private readonly SuiteBot _member;
    private readonly BotOwner _owner;
    private readonly PovadyrSuiteDirector _director;
    private readonly BossPovadyrReleaseSettings _settings;
    private readonly BossPovadyrEntryPoints _entryPoints;
    private readonly BossPovadyrCheatVision _cheatVision;
    private readonly BotGrenadeSpawner _grenadeSpawner;
    private int _lives;
    private int _healsAfterOtherTeleportUsed;
    private float _hiddenUntil;
    private float _nextEngagePointSearch;
    private float _nextGrenadeRequestAt;
    private float _nextPendingHideCheck;
    private float _nextRunSeenCheckAt;
    private float _runToCoverBlockedUntil;
    private bool _pendingHide;
    private bool _pendingHideRestoreHealth;
    private bool _retreatDisabled;

    public BossPovadyr(SuiteBot member, PovadyrSuiteDirector director)
    {
        _member = member;
        _owner = member.Bot;
        _director = director;
        _settings = director.ReleaseSettings;
        _entryPoints = new BossPovadyrEntryPoints(_owner);
        _cheatVision = new BossPovadyrCheatVision(_owner);
        _grenadeSpawner = new BotGrenadeSpawner(_owner);
        _lives = director.StageEventNames.Count;
        Retreat = new BossPovadyrRetreat(this, _owner, _settings);
        WeaponSelector = new PovadyrBossWeaponSelector(_owner);
    }

    public event Action<EBossPovadyrState> OnStateChanged;

    public EBossPovadyrState State { get; private set; } = EBossPovadyrState.WaitStage;
    public BossPovadyrRetreat Retreat { get; }
    public PovadyrBossWeaponSelector WeaponSelector { get; }

    public bool IsRunToCoverBlocked
    {
        get { return Time.time < _runToCoverBlockedUntil; }
    }

    public void Activate()
    {
        UnlimitGroupSize();
        TeleportToHide(false);
        ApplyStateChange(EBossPovadyrState.WaitStage);
    }

    public void BossLogicUpdate()
    {
        _cheatVision.Update(State is EBossPovadyrState.Fight or EBossPovadyrState.Retreat);
        if (TryPendingHide() || TrySpendLifeForLowHealth())
        {
            return;
        }

        if (State == EBossPovadyrState.Hidden)
        {
            TryTeleportToFight();
        }

        if (State == EBossPovadyrState.Fight)
        {
            TryRequestGrenadeThrow();
        }
    }

    public void OnGetHit()
    {
        if (!TrySpendLifeForLowHealth() && !_retreatDisabled && State == EBossPovadyrState.Fight)
        {
            ApplyStateChange(EBossPovadyrState.Retreat);
        }
    }

    public void OnStageActivated(bool isBossStageBound)
    {
        if (_member.IsReady && (isBossStageBound || State == EBossPovadyrState.WaitStage))
        {
            EnterHidden(false);
        }
    }

    public void OnRetreatCoverReached()
    {
        if (State == EBossPovadyrState.Retreat)
        {
            EnterHidden(true);
        }
    }

    public void OnRetreatSearchFailed()
    {
        if (State == EBossPovadyrState.Retreat && Retreat.RegisterSearchFail())
        {
            ApplyStateChange(EBossPovadyrState.Fight);
        }
    }

    public void DelayRunToCoverSeenCheck()
    {
        _nextRunSeenCheckAt = Time.time + _settings.RetreatSeenCheckDelaySec;
    }

    public bool ShouldStopRunToCover()
    {
        if (IsRunToCoverBlocked || Time.time < _nextRunSeenCheckAt)
        {
            return IsRunToCoverBlocked;
        }

        _nextRunSeenCheckAt = Time.time + RUN_TO_COVER_SEEN_CHECK_SEC;
        if (IsSeenByEnemies())
        {
            _runToCoverBlockedUntil = Time.time + RUN_TO_COVER_BLOCK_SEC;
        }

        return IsRunToCoverBlocked;
    }

    public bool IsSeenByEnemies()
    {
        var position = _owner.Position;
        foreach (var player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
        {
            var enemy = player.Position;
            if (
                (enemy - position).sqrMagnitude <= HIDE_UNSEEN_RADIUS * HIDE_UNSEEN_RADIUS
                && AIPlaceInfoPovadyrPhantom.IsPovadyrEnemy(player)
                && !Sight.IsBlocked(enemy, position)
            )
            {
                return true;
            }
        }

        return false;
    }

    // The group takes only as many bots as the first wave had, and the later ones have to join it too
    private void UnlimitGroupSize()
    {
        _owner.BotsGroup.TargetMembersCount = 0;
    }

    private void ApplyStateChange(EBossPovadyrState state)
    {
        if (State == EBossPovadyrState.Retreat)
        {
            Retreat.OnExit();
        }

        State = state;
        if (state == EBossPovadyrState.Hidden)
        {
            OnEnterHidden();
        }
        else if (state == EBossPovadyrState.Retreat)
        {
            Retreat.OnEnter();
        }

        OnStateChanged?.Invoke(state);
    }

    private void OnEnterHidden()
    {
        _nextEngagePointSearch = 0f;
        _hiddenUntil = Time.time + _settings.HiddenMinSec;
    }

    private bool TryPendingHide()
    {
        if (!_pendingHide || Time.time < _nextPendingHideCheck)
        {
            return false;
        }

        if (State != EBossPovadyrState.Hidden)
        {
            return EnterHidden(_pendingHideRestoreHealth);
        }

        _pendingHide = false;
        return false;
    }

    private bool EnterHidden(bool restoreHealth)
    {
        _pendingHide = IsSeenByEnemies();
        if (_pendingHide)
        {
            _pendingHideRestoreHealth = restoreHealth;
            _nextPendingHideCheck = Time.time + HIDE_UNSEEN_RETRY_SEC;
            return false;
        }

        if (!TeleportToHide(true))
        {
            FailHiddenToFight();
            return false;
        }

        if (restoreHealth)
        {
            TryHealAfterTeleport();
            WeaponSelector.ForceSwapAndLock();
        }

        ApplyStateChange(EBossPovadyrState.Hidden);
        return true;
    }

    private void FailHiddenToFight()
    {
        if (State != EBossPovadyrState.Fight)
        {
            ApplyStateChange(EBossPovadyrState.Fight);
        }
    }

    private bool TeleportToHide(bool withDissolve)
    {
        var from = _owner.Position;
        if (withDissolve)
        {
            _member.PlayDissolve();
        }

        _owner.Mover.Stop();
        if (!_member.TeleportToHide())
        {
            return false;
        }

        if (withDissolve)
        {
            TryLeaveGrenade(from, _member.HidePoint);
        }

        return true;
    }

    private void TryLeaveGrenade(Vector3 from, Vector3 to)
    {
        if (Vector3.Distance(from, to) >= LEAVE_GRENADE_MIN_TELEPORT_DIST)
        {
            _grenadeSpawner.TrySpawnAtFeet(from, LEAVE_GRENADE_PREWARM_SEC, ThrowWeapType.frag_grenade);
        }
    }

    private void TryHealAfterTeleport()
    {
        var health = _owner.GetPlayer.ActiveHealthController;
        var limit = _settings.MaxHealsAfterOtherTeleport;
        if (limit == 0 || _healsAfterOtherTeleportUsed < limit)
        {
            _healsAfterOtherTeleportUsed++;
            health.RestoreFullHealth();
            return;
        }

        foreach (var part in Enum.GetValues<EBodyPart>())
        {
            health.RemoveBleedingEffects(part);
        }
    }

    private bool IsBelowWaitHealth()
    {
        var health = _owner.GetPlayer.HealthController.GetBodyPartHealth(EBodyPart.Common);
        return health.Current < health.Maximum * BossPovadyrStableSettings.WaitStageHealthFraction;
    }

    private bool TrySpendLifeForLowHealth()
    {
        if (State == EBossPovadyrState.WaitStage || !IsBelowWaitHealth() || IsSeenByEnemies())
        {
            return false;
        }

        if (_lives == 0)
        {
            DisableRetreat();
            return false;
        }

        _lives--;
        EnterWaitStage();
        TryLeaveWaitStageWithoutEvent();
        return true;
    }

    private void EnterWaitStage()
    {
        if (TeleportToHide(true))
        {
            _owner.GetPlayer.ActiveHealthController.RestoreFullHealth();
        }

        ApplyStateChange(EBossPovadyrState.WaitStage);
    }

    private void TryLeaveWaitStageWithoutEvent()
    {
        if (!HasUnusedStageEvent())
        {
            EnterHidden(false);
        }
    }

    private bool HasUnusedStageEvent()
    {
        foreach (var eventId in _director.StageEventNames)
        {
            if (!_director.IsStageHandled(eventId))
            {
                return true;
            }
        }

        return false;
    }

    private void DisableRetreat()
    {
        _retreatDisabled = true;
        if (State == EBossPovadyrState.Retreat)
        {
            ApplyStateChange(EBossPovadyrState.Fight);
        }
    }

    private void TryTeleportToFight()
    {
        var stage = _director.FindBossStage();
        if (stage == null || Time.time < _hiddenUntil || Time.time < _nextEngagePointSearch)
        {
            return;
        }

        if (!_entryPoints.TryPick(stage.Area, out var position) || !_member.TeleportToFight(position))
        {
            _nextEngagePointSearch = Time.time + ENGAGE_POINT_RETRY_SEC;
            return;
        }

        ApplyStateChange(EBossPovadyrState.Fight);
        _cheatVision.Start();
    }

    private void TryRequestGrenadeThrow()
    {
        if (Time.time >= _nextGrenadeRequestAt)
        {
            _nextGrenadeRequestAt = Time.time + (RequestGrenadeThrow() ? GRENADE_REQUEST_COOLDOWN_SEC : GRENADE_REQUEST_RETRY_SEC);
        }
    }

    private bool RequestGrenadeThrow()
    {
        var enemy = _owner.Memory.GoalEnemy;
        if (
            _owner.BotRequestController.CurRequest != null
            || !_owner.WeaponManager.Grenades.HaveGrenade
            || enemy == null
            || !enemy.Person.HealthController.IsAlive
        )
        {
            return false;
        }

        var data = ThrowGrenadePointRequest.GetThrowTraectory(PickGrenadeTarget(enemy.CurrPosition), _owner, null, _owner.Position);
        return data != null
            && data.CanThrow
            && Vector3.Distance(data.ThrowPositions.StayPosition, _owner.Position) <= GRENADE_MAX_THROW_FROM_BOSS_DIST
            && _owner.BotsGroup.RequestsController.TryActivateThrowGrenadeRequest(_owner.GetPlayer.Cast<IPlayer>(), data, out _);
    }

    private Vector3 PickGrenadeTarget(Vector3 enemy)
    {
        if (Random.value < GRENADE_DOOR_CHANCE && TryPickDoorNearEnemy(enemy, out var door))
        {
            return door;
        }

        var offset = Random.insideUnitSphere * GRENADE_TARGET_NEAR_ENEMY_RADIUS;
        offset.y = 0f;
        return NavMesh.SamplePosition(enemy + offset, out var hit, GrenadeSampleDistance, NavMesh.AllAreas) ? hit.position : enemy;
    }

    private bool TryPickDoorNearEnemy(Vector3 enemy, out Vector3 position)
    {
        position = default;
        var covers = _owner.BotsController.CoversData;
        var voxel = covers.GetVoxelSafe(enemy);
        if (voxel == null)
        {
            return false;
        }

        var found = false;
        var closest = GRENADE_DOOR_NEAR_ENEMY_DIST;
        foreach (var near in covers.GetVoxelesExtended(voxel.IndexX, voxel.IndexY, voxel.IndexZ, 1, false))
        {
            foreach (var door in near.DoorLinks)
            {
                var distance = Vector3.Distance(door.MidOpen, enemy);
                if (distance <= closest)
                {
                    closest = distance;
                    position = door.MidOpen;
                    found = true;
                }
            }
        }

        return found;
    }
}
