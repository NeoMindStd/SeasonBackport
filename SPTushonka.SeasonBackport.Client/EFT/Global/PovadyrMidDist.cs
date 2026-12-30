using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.Povodyr.Brain;
using SPTushonka.SeasonBackport.Povodyr.Suite;
using UnityEngine;

public class PovadyrMidDist : BaseWedgeLayer
{
    private const int LayerPriority = 70;
    private const float HoldSeconds = 3f;
    private const float RecentHitSeconds = 4f;
    private const float DogFightDistance = 5f;
    private const float SuppressSeconds = 10f;
    private const float SuppressPauseSeconds = 20f;
    private const float NO_SUPPRESS_AFTER_TELEPORT_SEC = 15f;
    private const float NO_ROUND_HOLD_SEC = 10f;
    private const float NewCoverSeconds = 5f;
    private const float ALREADY_AT_COVER_DIST = 1.5f;
    private const float GroupMemorySeconds = 30f;
    private const float LostEnemySeconds = 10f;
    private const float RecentlySeenSeconds = 10f;
    private const float MinCoverShotSeconds = 3f;
    private const float MinFlankSeconds = 0.5f;
    private const float IDEAL_ENEMY_DIST = 20f;
    private const float IDEAL_ENEMY_DIST_MIN = 14f;
    private const float IDEAL_ENEMY_DIST_MAX = 26f;
    private const int IdealIterations = 40;
    private const int CoverIterations = 30;
    private const float SearchSeconds = 1f;
    private const float KEEP_DIST_COVER_RECHECK_SEC = 1f;
    private const int KEEP_DIST_COVER_SEARCH_RADIUS = 30;
    private const float KEEP_DIST_MOVE_TIMEOUT_SEC = 8f;
    private const float KEEP_DIST_COVER_STEP = 3f;

    private readonly SuiteBot _member;
    private float _possibleSuppress;
    private float _startSuppress;
    private float _endAttackMoving;
    private float _nextIdealCoverCheck;
    private float _nextKeepDistCoverSearch;
    private float _keepDistMoveUntil;
    private bool _keepDistance;
    private bool _keepDistMoving;
    private CustomNavigationPoint _keepDistCover;

    public PovadyrMidDist(IntPtr pointer)
        : base(pointer) { }

    internal PovadyrMidDist(SuiteBot member, BossPovadyrReleaseSettings settings)
        : this(ClassInjector.DerivedConstructorPointer<PovadyrMidDist>(), member, settings) { }

    private protected PovadyrMidDist(IntPtr pointer, SuiteBot member, BossPovadyrReleaseSettings settings)
        : base(pointer)
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<BaseWedgeLayer>(this, member.Bot, LayerPriority);
        _member = member;
        ReleaseSettings = settings;
    }

    [HideFromIl2Cpp]
    private protected BossPovadyrReleaseSettings ReleaseSettings { get; }

    public override string Name()
    {
        return "PovadyrMid";
    }

    public override bool ShallUseNow()
    {
        return _owner.Memory.GoalEnemy != null;
    }

    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        _keepDistMoving = false;
        OnBeforeWedgeDecision();
        var decision = Decide(_owner.Memory.GoalEnemy);
        OnDecisionMade(decision.Action);
        return decision;
    }

    public override AICoreActionEnd EndDogFight()
    {
        return _owner.Memory.GoalEnemy.IsVisible || GettedHitSoon() ? LayerResult.Continue : LayerResult.End("enemy hidden");
    }

    public override AICoreActionEnd EndAttackMoving()
    {
        if (!_keepDistMoving)
        {
            return Time.time > _endAttackMoving ? LayerResult.End("moved long enough") : base.EndAttackMoving();
        }

        if (_owner.IsIn(_keepDistCover))
        {
            return LayerResult.End("away in cover");
        }

        if (Time.time > _keepDistMoveUntil)
        {
            return LayerResult.End("away too long");
        }

        return _keepDistance ? LayerResult.Continue : LayerResult.End("away done");
    }

    public override AICoreActionEnd EndAttackMovingFlankToPoint()
    {
        if (Time.time - LastChangeDecision < MinFlankSeconds)
        {
            return LayerResult.Continue;
        }

        if (_owner.Mover.CurPath == null || !_owner.MoveByMiddleGraph._trackingGoRoundMoveActive)
        {
            DelayNextGoRound();
            return LayerResult.End("flank done");
        }

        return _keepDistance ? LayerResult.End("flank too close") : LayerResult.Continue;
    }

    public override AICoreActionEnd EndGoToEnemy()
    {
        return Time.time - _owner.Memory.GoalEnemy.GroupInfo.EnemyLastSeenTimeReal > LostEnemySeconds
            ? LayerResult.End("lost enemy")
            : FinishNodeLogic;
    }

    public override AICoreActionEnd EndRunToCover()
    {
        return FinishNodeLogic;
    }

    public override AICoreActionEnd EndHoldPosition()
    {
        var enemy = _owner.Memory.GoalEnemy;
        if (_endHoldEnable)
        {
            if (IsInSight(enemy))
            {
                return LayerResult.End("sees enemy");
            }

            if (Time.time <= _endHoldTime)
            {
                return LayerResult.Continue;
            }

            _endHoldEnable = false;
            return LayerResult.End("held long enough");
        }

        if (this.WannaChangeLook(false))
        {
            return LayerResult.End("change look");
        }

        if (WannaSupress())
        {
            return LayerResult.End("suppress");
        }

        if (!_keepDistance && WannaHelp())
        {
            return LayerResult.End("help");
        }

        if (IsInSight(enemy))
        {
            return LayerResult.End("sees enemy");
        }

        return _owner.Memory.IsInCover ? LayerResult.Continue : LayerResult.End("no cover");
    }

    public override AICoreActionEnd EndSuppressFromCover()
    {
        return Time.time - _startSuppress > SuppressSeconds ? LayerResult.End("suppressed") : LayerResult.Continue;
    }

    public override AICoreActionEnd EndSuppressFire()
    {
        return Time.time - _startSuppress > SuppressSeconds ? LayerResult.End("suppressed") : base.EndSuppressFire();
    }

    public override AICoreActionEnd EndShootFromCover()
    {
        if (this.WannaChangeLook(true))
        {
            return LayerResult.End("change look");
        }

        if (ShallEndHoldPositionCauseTime())
        {
            return LayerResult.End("held long enough");
        }

        if (_owner.Memory.GoalEnemy.UnseenSeconds < RecentlySeenSeconds && !_owner.Memory.IsInCover)
        {
            return LayerResult.End("no cover");
        }

        return Time.time - _startShootAsLook < MinCoverShotSeconds ? LayerResult.Continue : base.EndShootFromCover();
    }

    public override AICoreActionEnd EndAttackMovingFlank()
    {
        return _owner.Memory.IsInCover ? LayerResult.End("in cover") : LayerResult.Continue;
    }

    public override CustomNavigationPoint FindPoint(
        CoverSearchData data,
        Il2CppSystem.Func<CoverSearchData, CustomNavigationPoint> p,
        bool checkCurrent
    )
    {
        if (_keepDistance)
        {
            if (IsFree(_keepDistCover))
            {
                return _keepDistCover;
            }
        }
        else
        {
            var ideal = FindCoverAtIdealEnemyDistance();
            if (ideal != null)
            {
                _coverInMiddle = ideal;
                return ideal;
            }
        }

        return IsFree(_coverInMiddle) ? _coverInMiddle : StandartFindPoint(data, p, checkCurrent);
    }

    [HideFromIl2Cpp]
    private protected virtual void OnBeforeWedgeDecision() { }

    [HideFromIl2Cpp]
    private protected virtual void OnDecisionMade(BotLogicDecision action) { }

    [HideFromIl2Cpp]
    private protected virtual bool TryBeforeShootFromCover(
        EnemyInfo enemy,
        out AICoreActionResult<BotLogicDecision, CoreActionResultParams> result
    )
    {
        result = null;
        return false;
    }

    private protected void MoveTo(CustomNavigationPoint cover)
    {
        _coverInMiddle = cover;
        _owner.Memory.Spotted(false);
        _owner.Memory.SetCoverPoints(cover);
    }

    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> Decide(EnemyInfo enemy)
    {
        UpdateKeepDistanceMode(enemy);
        if (_keepDistance && TryKeepDistance(enemy, out var away))
        {
            return away;
        }

        if (GettedHitSoon())
        {
            return LayerResult.Do(BotLogicDecision.dogFight, "hit");
        }

        if (TryBeforeShootFromCover(enemy, out var early))
        {
            return early;
        }

        if (ShallShootFromCover(out var cause))
        {
            return LayerResult.Do(BotLogicDecision.shootFromCover, cause);
        }

        if (enemy.CanBeShot)
        {
            return enemy.Distance >= DogFightDistance
                ? LayerResult.Do(BotLogicDecision.shootFromPlace, "sees enemy")
                : LayerResult.Do(BotLogicDecision.dogFight, "enemy close");
        }

        if (WannaSupress())
        {
            _possibleSuppress = Time.time + SuppressPauseSeconds;
            _startSuppress = Time.time;
            _owner.SuppressShoot.Init(enemy);
            return LayerResult.Do(BotLogicDecision.suppressFire, "suppress");
        }

        if (!_keepDistance)
        {
            RecheckCoverAtMiddle();
            if (WannaHelp())
            {
                return DecideHelp();
            }
        }

        var memory = _owner.Memory;
        if (memory.IsInCover && (!SawEnemyLongTime() || Time.time - memory.ComeToCoverTime < NewCoverSeconds))
        {
            return Hold(HoldSeconds);
        }

        return this.LookOrHoldPosition("wait", MyExtensions.Random(4f, 8f), MyExtensions.Random(3f, 5f));
    }

    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> DecideHelp()
    {
        if (CanGoRound())
        {
            return AttackMovingFlankToPointWithGroupCooldown("flank");
        }

        _endAttackMoving = Time.time + NO_ROUND_HOLD_SEC;
        return _owner.Memory.IsInCover && IsAlreadyAtMidCoverTarget()
            ? Hold(NO_ROUND_HOLD_SEC)
            : LayerResult.Do(BotLogicDecision.attackMoving, "help");
    }

    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> Hold(float seconds)
    {
        return LayerResult.Do(HoldFor(seconds), "hold");
    }

    private bool IsAlreadyAtMidCoverTarget()
    {
        return _coverInMiddle == null
            || _owner.IsIn(_coverInMiddle)
            || (_owner.Position - _coverInMiddle.GroupPoint.Position).sqrMagnitude <= ALREADY_AT_COVER_DIST * ALREADY_AT_COVER_DIST;
    }

    private bool GettedHitSoon()
    {
        return Time.time - _owner.Memory.LastTimeHit < RecentHitSeconds;
    }

    private bool IsInSight(EnemyInfo enemy)
    {
        return enemy != null
            && enemy.IsVisible
            && (enemy.CanShoot || enemy.Distance < _owner.Settings.FileSettings.Cover.END_HOLD_IF_ENEMY_CLOSE_AND_VISIBLE);
    }

    private bool WannaSupress()
    {
        return Time.time - _member.LastTeleport > NO_SUPPRESS_AFTER_TELEPORT_SEC && SawEnemyLongTime() && Time.time > _possibleSuppress;
    }

    private bool SawEnemyLongTime()
    {
        var enemy = _owner.Memory.GoalEnemy;
        return enemy != null && enemy.Distance <= 50f && enemy.UnseenSeconds is > 10f and < 30f;
    }

    private bool WannaHelp()
    {
        var enemy = _owner.Memory.GoalEnemy;
        return enemy != null && Time.time - enemy.GroupInfo.EnemyLastSeenTimeReal < GroupMemorySeconds;
    }

    private bool IsFree(CustomNavigationPoint cover)
    {
        return cover != null && cover.GroupPoint.IsFreeById(_owner.Id);
    }

    private new void RecheckCoverAtMiddle()
    {
        if (Time.time >= _nextIdealCoverCheck)
        {
            _nextIdealCoverCheck = Time.time + SearchSeconds;
            var ideal = FindCoverAtIdealEnemyDistance();
            if (ideal != null)
            {
                _coverInMiddle = ideal;
                return;
            }
        }

        if (Time.time < _nextCheckCoverInMiddle)
        {
            return;
        }

        _nextCheckCoverInMiddle = Time.time + SearchSeconds;
        var position = _owner.Position;
        _coverInMiddle = _owner.Covers.GetClosestPoint(
            position,
            (Func<GroupPoint, bool>)(point => (point.Position - position).sqrMagnitude > NEXT_COVER_DELTA * NEXT_COVER_DELTA),
            false,
            CoverIterations
        );
    }

    private CustomNavigationPoint FindCoverAtIdealEnemyDistance()
    {
        var goal = _owner.Memory.GoalEnemy;
        if (goal == null)
        {
            return null;
        }

        var enemy = goal.CurrPosition;
        var current = _owner.Memory.BotCurrentCoverInfo.CovPoint;
        if (IsFree(current) && IsGoodEnemyDistance(current.GroupPoint.Position, enemy))
        {
            return current;
        }

        if (IsFree(_coverInMiddle) && IsGoodEnemyDistance(_coverInMiddle.GroupPoint.Position, enemy))
        {
            return _coverInMiddle;
        }

        var direction = GetFlat(_owner.Position - enemy);
        if (direction == Vector3.zero)
        {
            direction = GetFlat(_owner.LookDirection);
        }

        if (direction == Vector3.zero)
        {
            direction = Vector3.forward;
        }

        var center = enemy + direction * IDEAL_ENEMY_DIST;
        var id = _owner.Id;
        return _owner.Covers.GetClosestPoint(
                center,
                (Func<GroupPoint, bool>)(point => point.IsFreeById(id) && IsGoodEnemyDistance(point.Position, enemy)),
                false,
                IdealIterations
            ) ?? _owner.Covers.GetClosestPoint(center, (Func<GroupPoint, bool>)(point => point.IsFreeById(id)), false, IdealIterations);
    }

    private static Vector3 GetFlat(Vector3 direction)
    {
        direction.y = 0f;
        return direction.sqrMagnitude < 0.01f ? Vector3.zero : direction.normalized;
    }

    private static bool IsGoodEnemyDistance(Vector3 position, Vector3 enemy)
    {
        return (position - enemy).sqrMagnitude
            is >= IDEAL_ENEMY_DIST_MIN * IDEAL_ENEMY_DIST_MIN
                and <= IDEAL_ENEMY_DIST_MAX * IDEAL_ENEMY_DIST_MAX;
    }

    private void UpdateKeepDistanceMode(EnemyInfo enemy)
    {
        if (enemy == null)
        {
            return;
        }

        var unseen = enemy.UnseenSeconds;
        var distance = enemy.Distance;
        if (!_keepDistance && unseen < ReleaseSettings.KeepDistSeenSec && distance < ReleaseSettings.KeepDistEnemyDist)
        {
            _keepDistance = true;
            _keepDistCover = null;
            _nextKeepDistCoverSearch = 0f;
        }

        if (_keepDistance && unseen > ReleaseSettings.KeepDistSeenSec && distance > ReleaseSettings.KeepDistEnemyDist)
        {
            _keepDistance = false;
            _keepDistCover = null;
        }
    }

    [HideFromIl2Cpp]
    private bool TryKeepDistance(EnemyInfo enemy, out AICoreActionResult<BotLogicDecision, CoreActionResultParams> result)
    {
        result = null;
        if (enemy == null || enemy.Distance >= ReleaseSettings.KeepDistEnemyDist)
        {
            return false;
        }

        if (_owner.IsIn(_keepDistCover) || !IsKeepDistCoverValid(_keepDistCover, enemy))
        {
            _keepDistCover = null;
        }

        if (_keepDistCover == null && Time.time >= _nextKeepDistCoverSearch)
        {
            _nextKeepDistCoverSearch = Time.time + KEEP_DIST_COVER_RECHECK_SEC;
            _keepDistCover = FindKeepDistCover(enemy);
        }

        if (_keepDistCover == null)
        {
            return false;
        }

        MoveTo(_keepDistCover);
        _keepDistMoving = true;
        _keepDistMoveUntil = Time.time + KEEP_DIST_MOVE_TIMEOUT_SEC;
        result = LayerResult.Do(BotLogicDecision.attackMoving, "keep distance");
        return true;
    }

    private bool IsKeepDistCoverValid(CustomNavigationPoint cover, EnemyInfo enemy)
    {
        return IsFree(cover)
            && (cover.GroupPoint.Position - enemy.Person.Position).sqrMagnitude
                >= ReleaseSettings.KeepDistEnemyDist * ReleaseSettings.KeepDistEnemyDist;
    }

    private CustomNavigationPoint FindKeepDistCover(EnemyInfo enemy)
    {
        var position = _owner.Position;
        var enemyPosition = enemy.Person.Position;
        var minimum = Mathf.Max(ReleaseSettings.KeepDistEnemyDist, Vector3.Distance(position, enemyPosition)) + KEEP_DIST_COVER_STEP;
        var current = _owner.Memory.BotCurrentCoverInfo.CovPoint?.GroupPoint.Id;
        var enemies = new Il2CppSystem.Collections.Generic.HashSet<Vector3>();
        enemies.Add(enemyPosition);

        bool IsAway(GroupPoint point)
        {
            return point.IsFreeById(_owner.Id) && point.Id != current && (point.Position - enemyPosition).sqrMagnitude >= minimum * minimum;
        }

        return _owner.Covers.GetClosestPoint(
                position,
                (Func<GroupPoint, bool>)(point => IsAway(point) && point.HidesFrom(enemies, ReleaseSettings.KeepDistEnemyDist)),
                false,
                KEEP_DIST_COVER_SEARCH_RADIUS
            ) ?? _owner.Covers.GetClosestPoint(position, (Func<GroupPoint, bool>)IsAway, false, KEEP_DIST_COVER_SEARCH_RADIUS);
    }
}
