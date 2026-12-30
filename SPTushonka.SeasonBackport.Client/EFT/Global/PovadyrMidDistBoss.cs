using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.Povodyr.Brain;
using SPTushonka.SeasonBackport.Povodyr.Suite;
using UnityEngine;
using Random = UnityEngine.Random;

public class PovadyrMidDistBoss : PovadyrMidDist
{
    private const float PEEK_SHOOT_MIN_SEC = 2f;
    private const float PEEK_SHOOT_MAX_SEC = 3f;
    private const float PEEK_MAX_SEC = 5f;
    private const int PEEK_MIN_SHOTS = 2;
    private const float RecentlySeenSeconds = 10f;
    private const float HIDE_FURTHER_MOVE_TIMEOUT_SEC = 8f;
    private const float HIDE_FURTHER_STEP = 3f;
    private const float HIDE_FURTHER_MIN_DIST_TO_ENEMY = 10f;

    private readonly BossPovadyr _bossPovadyr;
    private readonly PovadyrApproachCheck _approach;
    private readonly Il2CppSystem.Action _onTriggerPressed;
    private bool _peekActive;
    private float _peekStart;
    private float _peekDuration;
    private int _peekShots;
    private bool _wantHideFurther;
    private bool _hideFurtherMoving;
    private float _hideFurtherMoveUntil;
    private CustomNavigationPoint _hideFurtherCover;

    public PovadyrMidDistBoss(IntPtr pointer)
        : base(pointer) { }

    internal PovadyrMidDistBoss(SuiteBot member, BossPovadyr boss, BossPovadyrReleaseSettings settings)
        : base(ClassInjector.DerivedConstructorPointer<PovadyrMidDistBoss>(), member, settings)
    {
        _bossPovadyr = boss;
        _approach = new PovadyrApproachCheck(member.Bot, settings);
        _onTriggerPressed = (Action)OnTriggerPressed;
        member.Bot.ShootData.add_OnTriggerPressed(_onTriggerPressed);
    }

    public override string Name()
    {
        return "PovadyrMidB";
    }

    public override void Dispose()
    {
        _owner.ShootData.remove_OnTriggerPressed(_onTriggerPressed);
        base.Dispose();
    }

    public override AICoreActionEnd EndHoldPosition()
    {
        _approach.Update();
        return _approach.CanAttack ? LayerResult.End("approach") : base.EndHoldPosition();
    }

    public override AICoreActionEnd EndGoToEnemy()
    {
        _approach.Update();
        return CanApproach(_owner.Memory.GoalEnemy) ? LayerResult.Continue : base.EndGoToEnemy();
    }

    public override AICoreActionEnd EndShootFromCover()
    {
        if (!_peekActive)
        {
            return base.EndShootFromCover();
        }

        if (_owner.Memory.GoalEnemy.UnseenSeconds < RecentlySeenSeconds && !_owner.Memory.IsInCover)
        {
            _peekActive = false;
            return LayerResult.End("no cover");
        }

        return TryEndPeek() ? LayerResult.End("peeked") : LayerResult.Continue;
    }

    public override AICoreActionEnd EndShootFromPlace()
    {
        return _peekActive && TryEndPeek() ? LayerResult.End("peeked") : base.EndShootFromPlace();
    }

    public override AICoreActionEnd EndRunToCover()
    {
        if (_bossPovadyr.ShouldStopRunToCover())
        {
            return LayerResult.End("seen");
        }

        return _hideFurtherMoving ? EndHideFurtherMove() : base.EndRunToCover();
    }

    public override AICoreActionEnd EndAttackMoving()
    {
        return _hideFurtherMoving ? EndHideFurtherMove() : base.EndAttackMoving();
    }

    public override CustomNavigationPoint FindPoint(
        CoverSearchData data,
        Il2CppSystem.Func<CoverSearchData, CustomNavigationPoint> p,
        bool checkCurrent
    )
    {
        return _hideFurtherMoving && !_hideFurtherCover.IsSpotted ? _hideFurtherCover : base.FindPoint(data, p, checkCurrent);
    }

    [HideFromIl2Cpp]
    private protected override void OnBeforeWedgeDecision()
    {
        _hideFurtherMoving = false;
    }

    [HideFromIl2Cpp]
    private protected override void OnDecisionMade(BotLogicDecision action)
    {
        var isShooting = action is BotLogicDecision.shootFromCover or BotLogicDecision.shootFromPlace;
        if (isShooting && !_peekActive)
        {
            StartPeek();
        }

        _peekActive = isShooting;
    }

    [HideFromIl2Cpp]
    private protected override bool TryBeforeShootFromCover(
        EnemyInfo enemy,
        out AICoreActionResult<BotLogicDecision, CoreActionResultParams> result
    )
    {
        if (CanApproach(enemy))
        {
            result = LayerResult.Do(BotLogicDecision.goToEnemy, "approach");
            return true;
        }

        return TryHideFurther(out result);
    }

    [HideFromIl2Cpp]
    private bool TryHideFurther(out AICoreActionResult<BotLogicDecision, CoreActionResultParams> result)
    {
        result = null;
        if (!_wantHideFurther)
        {
            return false;
        }

        _wantHideFurther = false;
        _hideFurtherCover = FindHideFurtherCover();
        if (_hideFurtherCover == null)
        {
            return false;
        }

        _hideFurtherMoving = true;
        _hideFurtherMoveUntil = Time.time + HIDE_FURTHER_MOVE_TIMEOUT_SEC;
        MoveTo(_hideFurtherCover);
        result = HideFurtherMoveDecision();
        return true;
    }

    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> HideFurtherMoveDecision()
    {
        return LayerResult.Do(_bossPovadyr.IsRunToCoverBlocked ? BotLogicDecision.attackMoving : BotLogicDecision.runToCover, "hide");
    }

    private bool CanApproach(EnemyInfo enemy)
    {
        return _approach.CanAttack && enemy != null && !enemy.IsVisible;
    }

    private bool TryEndPeek()
    {
        var seconds = Time.time - _peekStart;
        if ((seconds < _peekDuration || _peekShots < PEEK_MIN_SHOTS) && seconds < PEEK_MAX_SEC)
        {
            return false;
        }

        _peekActive = false;
        _wantHideFurther = Random.value < ReleaseSettings.PeekHideFurtherChance;
        return true;
    }

    private AICoreActionEnd EndHideFurtherMove()
    {
        if (!_owner.IsIn(_hideFurtherCover) && !_hideFurtherCover.IsSpotted && Time.time <= _hideFurtherMoveUntil)
        {
            return LayerResult.Continue;
        }

        _hideFurtherMoving = false;
        return LayerResult.End("hidden");
    }

    private CustomNavigationPoint FindHideFurtherCover()
    {
        var hasTarget = _owner.TryGetGoalPosition(out var target);
        var minimum = hasTarget ? Vector3.Distance(_owner.Position, target) + HIDE_FURTHER_STEP : 0f;
        var farDistance = BossPovadyrStableSettings.RetreatCoverSearchTargetDist;
        var cover = hasTarget && minimum < farDistance ? SearchHideFurtherPass(target, farDistance) : null;
        return cover ?? SearchHideFurtherPass(target, minimum);
    }

    private CustomNavigationPoint SearchHideFurtherPass(Vector3 target, float minimum)
    {
        var enemies = new Il2CppSystem.Collections.Generic.HashSet<Vector3>();
        _owner.CollectEnemyPositions(enemies);
        var current = _owner.Memory.BotCurrentCoverInfo.CovPoint?.GroupPoint.Id;

        bool IsGood(GroupPoint point)
        {
            return point.Id != current
                && (minimum == 0f || (point.Position - target).sqrMagnitude >= minimum * minimum)
                && point.HidesFrom(enemies, HIDE_FURTHER_MIN_DIST_TO_ENEMY);
        }

        return _owner.Covers.FindClosestPoint(_owner.Position, 0f, _owner.Position, false, (Func<GroupPoint, bool>)IsGood, false);
    }

    private void StartPeek()
    {
        _peekStart = Time.time;
        _peekDuration = MyExtensions.Random(PEEK_SHOOT_MIN_SEC, PEEK_SHOOT_MAX_SEC);
        _peekShots = 0;
    }

    private void OnTriggerPressed()
    {
        _peekShots++;
    }
}
