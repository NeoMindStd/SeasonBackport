using System;
using System.Collections.Generic;
using EFT;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.Povodyr.Brain;
using SPTushonka.SeasonBackport.Povodyr.Suite;
using UnityEngine;

public class PovadyrRetreatLayer : BaseLogicLayer
{
    private const int LayerPriority = 200;
    private const float REFRESH_WHILE_RUNNING_SEC = 8f;
    private const float RETRY_NO_POINT_SEC = 5f;
    private const float FURTHER_SEARCH_RETRY_SEC = 2f;
    private const float FURTHER_STEP = 3f;
    private const float MIN_DIST_TO_ENEMY = 10f;
    private const float MIN_DIST_FROM_FAILED_COVER = 10f;

    private readonly BossPovadyr _bosslogic;
    private readonly HashSet<int> _failedCoverIds = [];
    private readonly List<Vector3> _failedCoverPositions = [];
    private readonly Il2CppSystem.Collections.Generic.HashSet<Vector3> _enemyPositions;
    private CustomNavigationPoint _hideCover;
    private float _nextRefresh;
    private float _nextSearch;
    private float _nextFurtherSearch;
    private float _minTargetDist;
    private bool _attackMovingFurther;

    public PovadyrRetreatLayer(IntPtr pointer)
        : base(pointer) { }

    internal PovadyrRetreatLayer(BotOwner bot, BossPovadyr boss)
        : base(ClassInjector.DerivedConstructorPointer<PovadyrRetreatLayer>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<BaseLogicLayer>(this, bot, LayerPriority);
        _bosslogic = boss;
        _enemyPositions = new Il2CppSystem.Collections.Generic.HashSet<Vector3>();
    }

    private bool IsInHideCover
    {
        get { return _owner.IsIn(_hideCover) && IsHideCoverValid(_hideCover); }
    }

    public override string Name()
    {
        return "PovadyrRetreat";
    }

    public override bool ShallUseNow()
    {
        return true;
    }

    public override void OnActivate()
    {
        _hideCover = null;
        _failedCoverIds.Clear();
        _failedCoverPositions.Clear();
        _nextSearch = 0f;
        _minTargetDist = 0f;
        _nextFurtherSearch = 0f;
        _attackMovingFurther = false;
    }

    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        _attackMovingFurther = false;
        if (_bosslogic.Retreat.IsTeleportReady)
        {
            _bosslogic.OnRetreatCoverReached();
            return Hold();
        }

        if (!IsInHideCover)
        {
            FindHidePoint();
            if (_hideCover == null)
            {
                return Hold();
            }

            if (_bosslogic.IsRunToCoverBlocked)
            {
                return MoveCarefully();
            }

            _owner.Memory.SetCoverPoints(_hideCover);
            _bosslogic.DelayRunToCoverSeenCheck();
            return LayerResult.Do(BotLogicDecision.runToCover, "retreat");
        }

        switch (_bosslogic.Retreat.CheckTeleport())
        {
            case TeleportCheck.Ready:
                _bosslogic.OnRetreatCoverReached();
                return Hold();
            case TeleportCheck.Counting:
                return Hold();
            case var check when TryRetargetFurther(check):
                FindHidePoint();
                return MoveCarefully();
            default:
                return Hold();
        }
    }

    public override AICoreActionEnd ShallEndCurrentDecision(AICoreActionResult<BotLogicDecision, CoreActionResultParams> curDecision)
    {
        return curDecision.Action switch
        {
            BotLogicDecision.runToCover => EndRunToCover(),
            BotLogicDecision.attackMoving => EndAttackMoving(),
            BotLogicDecision.holdPosition => EndHoldPosition(),
            _ => FinishNodeLogic,
        };
    }

    public override AICoreActionEnd EndRunToCover()
    {
        if (TryHideNow())
        {
            return LayerResult.End("teleported");
        }

        if (_bosslogic.ShouldStopRunToCover())
        {
            return LayerResult.End("seen");
        }

        return HasMoveEnded() ? LayerResult.End("cover reached or bad") : LayerResult.Continue;
    }

    public override AICoreActionEnd EndAttackMoving()
    {
        if (TryHideNow())
        {
            return LayerResult.End("teleported");
        }

        if (!_attackMovingFurther)
        {
            return FinishNodeLogic;
        }

        return HasMoveEnded() ? LayerResult.End("cover reached or bad") : LayerResult.Continue;
    }

    public override AICoreActionEnd EndHoldPosition()
    {
        if (!IsInHideCover)
        {
            FindHidePoint();
            return _hideCover == null ? LayerResult.Continue : LayerResult.End("cover found");
        }

        if (TryHideNow())
        {
            return LayerResult.End("teleported");
        }

        return Time.time < _nextFurtherSearch ? LayerResult.Continue : LayerResult.End("search farther");
    }

    public override CustomNavigationPoint FindPoint(
        CoverSearchData data,
        Il2CppSystem.Func<CoverSearchData, CustomNavigationPoint> p,
        bool checkCurrent
    )
    {
        FindHidePoint();
        return _hideCover != null && !_hideCover.IsSpotted ? _hideCover : StandartFindPoint(data, p, checkCurrent);
    }

    private static AICoreActionResult<BotLogicDecision, CoreActionResultParams> Hold()
    {
        return LayerResult.Do(BotLogicDecision.holdPosition, "retreat");
    }

    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> MoveCarefully()
    {
        _attackMovingFurther = true;
        _owner.Memory.SetCoverPoints(_hideCover);
        return LayerResult.Do(BotLogicDecision.attackMoving, "retreat");
    }

    private bool TryHideNow()
    {
        if (_bosslogic.Retreat.CheckTeleport() != TeleportCheck.Ready)
        {
            return false;
        }

        _bosslogic.OnRetreatCoverReached();
        return true;
    }

    private bool HasMoveEnded()
    {
        return _hideCover == null || _owner.IsIn(_hideCover) || !IsHideCoverValid(_hideCover);
    }

    private void FindHidePoint()
    {
        if (_hideCover != null && IsHideCoverValid(_hideCover))
        {
            if (Time.time >= _nextRefresh)
            {
                _nextRefresh = Time.time + REFRESH_WHILE_RUNNING_SEC;
                _hideCover = SearchHideCover() ?? _hideCover;
            }

            return;
        }

        if (_hideCover != null)
        {
            _failedCoverIds.Add(_hideCover.GroupPoint.Id);
            _failedCoverPositions.Add(_hideCover.GroupPoint.Position);
            _hideCover = null;
        }

        if (Time.time < _nextSearch)
        {
            return;
        }

        _hideCover = SearchHideCover();
        if (_hideCover != null)
        {
            _nextRefresh = Time.time + REFRESH_WHILE_RUNNING_SEC;
            return;
        }

        _nextSearch = Time.time + RETRY_NO_POINT_SEC;
        _bosslogic.OnRetreatSearchFailed();
    }

    private bool TryRetargetFurther(TeleportCheck check)
    {
        if (Time.time < _nextFurtherSearch)
        {
            return false;
        }

        _nextFurtherSearch = Time.time + FURTHER_SEARCH_RETRY_SEC;
        var lastMinimum = _minTargetDist;
        var distance = _owner.TryGetTargetPosition(out var target) ? Vector3.Distance(_owner.Position, target) : 0f;
        _minTargetDist = distance + FURTHER_STEP;

        var cover = SearchHideCover();
        if (cover != null && cover.GroupPoint.Id != _hideCover.GroupPoint.Id)
        {
            _hideCover = cover;
            _nextRefresh = Time.time + REFRESH_WHILE_RUNNING_SEC;
            return true;
        }

        _minTargetDist = lastMinimum;
        if (check == TeleportCheck.TargetTooClose)
        {
            _bosslogic.OnRetreatSearchFailed();
        }

        return false;
    }

    private bool IsHideCoverValid(CustomNavigationPoint cover)
    {
        if (cover.IsSpotted)
        {
            return false;
        }

        _owner.CollectEnemyPositions(_enemyPositions);
        return cover.GroupPoint.HidesFrom(_enemyPositions, MIN_DIST_TO_ENEMY);
    }

    private CustomNavigationPoint SearchHideCover()
    {
        _owner.CollectEnemyPositions(_enemyPositions);
        var position = _owner.Position;
        var hasTarget = _owner.TryGetTargetPosition(out var target);

        bool IsGood(GroupPoint point)
        {
            return !_failedCoverIds.Contains(point.Id)
                && !IsCloseToFailed(point.Position)
                && (!hasTarget || (point.Position - target).sqrMagnitude >= _minTargetDist * _minTargetDist)
                && point.HidesFrom(_enemyPositions, MIN_DIST_TO_ENEMY);
        }

        bool IsOnOwnSide(GroupPoint point)
        {
            var toPoint = point.Position - target;
            var toBot = position - target;
            return toPoint.x * toBot.x + toPoint.z * toBot.z > 0f;
        }

        var cover = hasTarget ? _owner.FindClosestCover(point => IsOnOwnSide(point) && IsGood(point)) : null;
        return cover ?? _owner.FindClosestCover(IsGood);
    }

    private bool IsCloseToFailed(Vector3 position)
    {
        foreach (var failed in _failedCoverPositions)
        {
            if ((failed - position).sqrMagnitude < MIN_DIST_FROM_FAILED_COVER * MIN_DIST_FROM_FAILED_COVER)
            {
                return true;
            }
        }

        return false;
    }
}
