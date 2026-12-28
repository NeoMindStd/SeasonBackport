using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Inertia.Patches;

public class SprintToIdleMotionPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SprintToIdleTransitionState), nameof(SprintToIdleTransitionState.BlendMotion));
    }

    [PatchPrefix]
    public static bool PatchPrefix(SprintToIdleTransitionState __instance, ref Vector3 __0, float __1)
    {
        var context = __instance.MovementContext;
        __0 = MotionPreservation.Blend(context, __0, __1, context.CachedSprintTransitionMotionPreservation);
        return false;
    }
}
