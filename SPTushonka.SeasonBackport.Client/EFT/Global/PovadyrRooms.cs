using System;
using EFT;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.Povodyr.Brain;
using UnityEngine;

public class PovadyrRooms : WedgeRooms
{
    private const int LayerPriority = 82;
    private const float SeenHoldSeconds = 4f;
    private const float WANNA_HELP_NO_SIGHT_SEC = 15f;
    private const float SuppressSeconds = 6f;
    private const float MinSuppressDistance = 7f;
    private const float ForgottenSeconds = 40f;
    private const float CoverSeconds = 10f;
    private const float CoverChangeSeconds = 25f;

    public PovadyrRooms(IntPtr pointer)
        : base(pointer) { }

    public PovadyrRooms(BotOwner bot, BossWedgeDistTracker distance)
        : base(ClassInjector.DerivedConstructorPointer<PovadyrRooms>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<WedgeRooms>(this, bot, LayerPriority, distance);
    }

    public override string Name()
    {
        return "PovadyrRooms";
    }

    public override AICoreActionResult<BotLogicDecision, CoreActionResultParams> GetDecision()
    {
        var hasArrived = _endAttacklMoving;
        _endAttacklMoving = false;

        var memory = _owner.Memory;
        var enemy = memory.GoalEnemy;
        if (_owner.Medecine.Stimulators.Using)
        {
            return LayerResult.Do(BotLogicDecision.healStimulators, "stimulator");
        }

        if (ShallShootFromCover(out var cause))
        {
            return LayerResult.Do(BotLogicDecision.shootFromCover, cause);
        }

        if (enemy.CanBeShot)
        {
            return LayerResult.Do(BotLogicDecision.shootFromPlace, "sees enemy");
        }

        if (ShallTryStimulatorsInRooms(enemy))
        {
            return LayerResult.Do(BotLogicDecision.healStimulators, "stimulator");
        }

        var unseen = enemy.UnseenSeconds;
        if (unseen < SeenHoldSeconds)
        {
            return LayerResult.Do(HoldFor(SeenHoldSeconds + 0.1f), "just seen");
        }

        if (WannaHelp() && CanGoRound())
        {
            return AttackMovingFlankToPointWithGroupCooldown("flank");
        }

        var lastPosition = enemy.GroupInfo.EnemyLastVisiblePosition + Vector3.up;
        var isFar = (_owner.Position - lastPosition).sqrMagnitude > MinSuppressDistance * MinSuppressDistance;
        if ((hasArrived || unseen < SuppressSeconds) && isFar && ShouldDoSuppress())
        {
            return Suppress(lastPosition);
        }

        if (memory.IsInCover)
        {
            if (unseen > ForgottenSeconds)
            {
                return DecideForgotten();
            }

            if (Time.time - memory.ComeToCoverTime > CoverSeconds)
            {
                memory.Spotted(false);
                return LayerResult.Do(HoldFor(1f), "cover used up");
            }
        }

        if (unseen is > 12f and < 20f && ShouldDoSuppress())
        {
            return Suppress(lastPosition);
        }

        return !memory.IsInCover || GetHitRecently()
            ? LayerResult.Do(BotLogicDecision.attackMoving, "no cover")
            : this.LookOrHoldPosition("wait", 5f, 10f);
    }

    public override AICoreActionEnd EndHoldPosition()
    {
        var memory = _owner.Memory;
        var enemy = memory.GoalEnemy;
        if (GetHitRecently())
        {
            return LayerResult.End("hit");
        }

        if (enemy != null && ShallTryStimulatorsInRooms(enemy))
        {
            return LayerResult.End("stimulator");
        }

        if (WannaHelp() && CanGoRound())
        {
            return LayerResult.End("help");
        }

        if (ShallEndHoldPositionCauseTime())
        {
            return LayerResult.End("held long enough");
        }

        if (!memory.IsInCover && !_endHoldEnable)
        {
            return LayerResult.End("no cover");
        }

        return enemy != null && enemy.CanBeShot ? LayerResult.End("sees enemy") : LayerResult.Continue;
    }

    private new bool WannaHelp()
    {
        var enemy = _owner.Memory.GoalEnemy;
        return enemy != null && enemy.UnseenSeconds > WANNA_HELP_NO_SIGHT_SEC;
    }

    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> DecideForgotten()
    {
        if (Time.time - _lastChangeCover <= CoverChangeSeconds)
        {
            return this.LookOrHoldPosition("wait", 6f, 10f);
        }

        _lastChangeCover = Time.time;
        _owner.Memory.Spotted(false);
        return CanGoRound()
            ? AttackMovingFlankToPointWithGroupCooldown("flank")
            : LayerResult.Do(BotLogicDecision.attackMoving, "new cover");
    }

    private AICoreActionResult<BotLogicDecision, CoreActionResultParams> Suppress(Vector3 position)
    {
        _owner.SuppressShoot.InitToPoint(position);
        return LayerResult.Do(BotLogicDecision.suppressFire, "suppress");
    }
}
