using System;
using EFT;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.Povodyr.Brain;
using UnityEngine;

public class PovadyrTargetLayer : WedgeTargetLayer
{
    private const int LayerPriority = 40;
    private const float MAX_COVER_HEIGHT_DIFF = 0.7f;
    private const float HOLD_AFTER_REJECT_SEC = 5f;

    private float _holdUntil;

    public PovadyrTargetLayer(IntPtr pointer)
        : base(pointer) { }

    public PovadyrTargetLayer(BotOwner bot)
        : base(ClassInjector.DerivedConstructorPointer<PovadyrTargetLayer>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<WedgeTargetLayer>(this, bot, LayerPriority);
    }

    private bool IsHoldingAfterReject
    {
        get { return Time.time < _holdUntil && !_owner.Memory.IsInCover; }
    }

    public override string Name()
    {
        return "PovTarget";
    }

    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        if (IsHoldingAfterReject)
        {
            return LayerResult.Do(BotLogicDecision.holdPosition, "cover too high");
        }

        if (Time.time > _nextCoverChnage)
        {
            _nextCoverChnage = Time.time + MyExtensions.Random(6f, 15f);
            _owner.Memory.Spotted(false);
        }

        return _owner.Memory.IsInCover
            ? LookOrHold("wait", MyExtensions.Random(14f, 19f), MyExtensions.Random(4f, 6f))
            : LayerResult.Do(BotLogicDecision.attackMoving, "no cover");
    }

    public override CustomNavigationPoint FindPoint(
        CoverSearchData data,
        Il2CppSystem.Func<CoverSearchData, CustomNavigationPoint> p,
        bool checkCurrent
    )
    {
        if (Time.time < _holdUntil)
        {
            return null;
        }

        var cover = base.FindPoint(data, p, checkCurrent);
        if (!IsTooHigh(cover))
        {
            return cover;
        }

        StartHoldAfterReject();
        return null;
    }

    public override AICoreActionEnd EndAttackMoving()
    {
        return TryRejectHighCover() ? LayerResult.End("cover too high") : base.EndAttackMoving();
    }

    public override AICoreActionEnd EndRunToCover()
    {
        return TryRejectHighCover() ? LayerResult.End("cover too high") : FinishNodeLogic;
    }

    public override AICoreActionEnd EndHoldPosition()
    {
        if (IsHoldingAfterReject)
        {
            return LayerResult.Continue;
        }

        if (ShallEndHoldPositionCauseTime())
        {
            _owner.Memory.Spotted(false);
            return LayerResult.End("held long enough");
        }

        return EndWaiting(false);
    }

    public override AICoreActionEnd EndShootFromCover()
    {
        return ShallEndHoldPositionCauseTime() ? LayerResult.End("held long enough") : EndWaiting(true);
    }

    private AICoreActionEnd EndWaiting(bool isShooting)
    {
        if (_boss.BossLogic.WannaChangeLook(isShooting))
        {
            return LayerResult.End("change look");
        }

        if (!_owner.Memory.IsInCover)
        {
            return LayerResult.End("no cover");
        }

        var enemy = _owner.Memory.GoalEnemy;
        return enemy != null && enemy.CanBeShot ? LayerResult.End("sees enemy") : LayerResult.Continue;
    }

    private bool TryRejectHighCover()
    {
        if (!IsTooHigh(_owner.Memory.BotCurrentCoverInfo.CovPoint))
        {
            return false;
        }

        _owner.Memory.SetCoverPoints(null);
        StartHoldAfterReject();
        return true;
    }

    private void StartHoldAfterReject()
    {
        _owner.Mover.Stop();
        _holdUntil = Time.time + HOLD_AFTER_REJECT_SEC;
    }

    private bool IsTooHigh(CustomNavigationPoint cover)
    {
        return cover != null && Mathf.Abs(cover.GroupPoint.Position.y - _owner.Position.y) > MAX_COVER_HEIGHT_DIFF;
    }
}
