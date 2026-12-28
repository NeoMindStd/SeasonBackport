using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Bots.Doors;
using UnityEngine;
using UnityEngine.AI;

namespace SPTushonka.SeasonBackport.Bots.Patches;

public class RetreatDoorPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotDogFight), nameof(BotDogFight.CheckSpaceForRetreat));
    }

    // An empty path tells the postfix that the method gave up before it looked for one
    [PatchPrefix]
    public static void PatchPrefix(BotDogFight __instance)
    {
        __instance._pathCached.ClearCorners();
        DoorOpenerState.Get(__instance._owner.DoorOpener).IsRetreatBlocked = false;
    }

    [PatchPostfix]
    public static void PatchPostfix(BotDogFight __instance, ref bool __result)
    {
        var path = __instance._pathCached;
        if (path.status != NavMeshPathStatus.PathComplete)
        {
            return;
        }

        var opener = DoorOpenerState.Get(__instance._owner.DoorOpener);
        if (opener.PathCrossesOpenDoor(path.corners))
        {
            opener.IsRetreatBlocked = true;
            __result = false;
        }
    }
}

public class DogFightPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotDogFight), nameof(BotDogFight.Fight));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BotDogFight __instance, bool __runOriginal)
    {
        if (!__runOriginal)
        {
            return false;
        }

        var opener = DoorOpenerState.Get(__instance._owner.DoorOpener);
        if (Time.time > __instance._nextRecalc)
        {
            Fight(__instance, opener);
        }

        if (opener.MoveBlockedUntil > Time.time)
        {
            __instance._owner.Mover.Stop();
        }

        return false;
    }

    private static void Fight(BotDogFight fight, DoorOpenerState opener)
    {
        var owner = fight._owner;
        var enemy = owner.Memory.GoalEnemy;
        opener.MoveBlockedUntil = 0f;
        if (enemy == null)
        {
            fight._pursuitInProgress = false;
            return;
        }

        fight._nextRecalc = Time.time + 1f;
        if (!fight._pursuitInProgress)
        {
            if (fight.CheckSpaceForRetreat(out var retreatPoint))
            {
                owner.GoToPoint(retreatPoint, true, -1f, false, false);
                return;
            }

            if (opener.IsRetreatBlocked)
            {
                opener.MoveBlockedUntil = fight._nextRecalc;
                return;
            }
        }

        if (enemy.CanShoot)
        {
            fight._pursuitInProgress = false;
            fight.StartShootFromPlace();
            return;
        }

        if (opener.LineCrossesOpenDoor(owner.Position, enemy.CurrPosition))
        {
            fight._pursuitInProgress = false;
            opener.MoveBlockedUntil = fight._nextRecalc;
            return;
        }

        fight._pursuitInProgress = true;
        owner.MoveToEnemyData.TryMoveToEnemy(enemy.CurrPosition);
    }
}
