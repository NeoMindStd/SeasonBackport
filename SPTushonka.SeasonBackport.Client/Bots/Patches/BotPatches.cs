using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Bots.Doors;
using SPTushonka.SeasonBackport.LeftPlayers;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Bots.Patches;

public class BotCreatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotOwner), nameof(BotOwner.Create));
    }

    [PatchPostfix]
    public static void PatchPostfix(BotOwner __result)
    {
        __result.ArtilleryDangerPlace._NoReactionToArtillery = __result.IgnoresArtillery;
        AlwaysOnLights.Roll(__result);
        GoalHeights.Remember(__result);
    }
}

public class ChangedCoverPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GoToCoverPoint), nameof(GoToCoverPoint.UpdateNodeByBrain));
    }

    [PatchPrefix]
    public static void PatchPrefix(GoToCoverPoint __instance, MoveToCoverActionResultData data)
    {
        if (
            __instance._moving
            && !__instance._start
            && data != null
            && data.Point?.Pointer != __instance._owner.Memory.BotCurrentCoverInfo.CovPoint?.Pointer
        )
        {
            __instance._moving = false;
        }
    }
}

public class ApproachPatch : ModulePatch
{
    private const float DIRECTION_SMOOTHING = 0.1f;
    private const float ReferenceFrameRate = 60f;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ApproachState), nameof(ApproachState.Approach));
    }

    [PatchPrefix]
    public static void PatchPrefix(ApproachState __instance, out Vector3 __state)
    {
        __state = __instance._localDirection;
    }

    // The game applies the smoothing once per frame, so low frame rates turn slower
    [PatchPostfix]
    public static void PatchPostfix(ApproachState __instance, float dt, Vector3 __state)
    {
        var share = Mathf.Clamp01(DIRECTION_SMOOTHING * dt * ReferenceFrameRate) / DIRECTION_SMOOTHING;
        var direction = __state + (__instance._localDirection - __state) * share;
        __instance._localDirection = direction;
        __instance.MovementContext.MovementDirection = new Vector2(direction.x, direction.z);
    }
}

public class GroupChangePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.PropertySetter(typeof(BotOwner), nameof(BotOwner.BotsGroup));
    }

    [PatchPostfix]
    public static void PatchPostfix(BotOwner __instance, BotsGroup value)
    {
        var memory = __instance.Memory;
        if (memory != null)
        {
            memory._botsGroup = value;
        }
    }
}

public class BotsRaidEndPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Dispose));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        AlwaysOnLights.Clear();
        GoalHeights.Clear();
        CoverLists.Clear();
        NeutralRoles.Clear();
        ZryachiyIntruders.Clear();
        DoorOpenerState.Clear();
        DoorLinks.Clear();
        UpdateHostilityStatusPatch.Clear();
    }
}
