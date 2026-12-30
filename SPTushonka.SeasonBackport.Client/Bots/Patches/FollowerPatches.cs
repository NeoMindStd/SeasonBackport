using System.Reflection;
using EFT;
using HarmonyLib;
using Il2CppSystem;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Bots.Patches;

// The game reports a new follower before he knows his boss, so the boss logic gives him no place to stay
public class FollowerJoinPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotBoss), nameof(BotBoss.OfferSelf));
    }

    [PatchPrefix]
    public static void PatchPrefix(BotBoss __instance, IBotOwner offer, out Action<IBotOwner, FollowerStatusChange> __state)
    {
        __state = null;
        if (!offer.BotFollower.HaveBoss)
        {
            __state = __instance.OnFollowerStatusChangeField;
            __instance.OnFollowerStatusChangeField = null;
        }
    }

    [PatchFinalizer]
    public static void PatchFinalizer(BotBoss __instance, IBotOwner offer, Action<IBotOwner, FollowerStatusChange> __state)
    {
        if (__state == null)
        {
            return;
        }

        var added = __instance.OnFollowerStatusChangeField;
        __instance.OnFollowerStatusChangeField = __state;
        if (added != null)
        {
            __instance.add_OnFollowerStatusChange(added);
        }

        if (offer.BotFollower.HaveBoss)
        {
            __instance.OnFollowerStatusChangeField.Invoke(offer, FollowerStatusChange.Add);
        }
    }
}

public class FollowerCatchUpPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(FollowerOneByOne), nameof(FollowerOneByOne.Update));
    }

    [PatchPrefix]
    public static bool PatchPrefix(FollowerOneByOne __instance)
    {
        var bot = __instance._owner;
        var hands = bot.WeaponManager.ShootController;
        if (hands != null && hands.IsAiming)
        {
            bot.PeaceHardAim.EndAim();
        }

        var leader = __instance._persuitable;
        if (!__instance._closeToPoint || leader == null || leader.IsDead)
        {
            return true;
        }

        var patrolPoint = __instance.BossPatrolPoint();
        if (patrolPoint == null)
        {
            return true;
        }

        __instance.ObserveUpdate();
        __instance.GoLikeBoss();
        UpdateCatchUpSprint(bot, patrolPoint.Position);
        bot.Mover.SetTargetMoveSpeed(1f);
        return false;
    }

    private static void UpdateCatchUpSprint(BotOwner bot, Vector3 target)
    {
        var move = bot.Settings.FileSettings.Move;
        var distance = (target - bot.Position).sqrMagnitude;
        if (distance > move.ONE_BY_ONE_SPRINT_BEGIN_DIST * move.ONE_BY_ONE_SPRINT_BEGIN_DIST)
        {
            bot.Sprint(true);
        }
        else if (distance < move.ONE_BY_ONE_SPRINT_FINISH_DIST * move.ONE_BY_ONE_SPRINT_FINISH_DIST)
        {
            bot.Mover.Sprint(false);
        }
    }
}
