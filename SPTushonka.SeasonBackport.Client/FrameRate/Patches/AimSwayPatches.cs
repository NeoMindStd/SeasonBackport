using System.Reflection;
using EFT.Animations;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.FrameRate.Patches;

public class AimSwayPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.LerpCamera));
    }

    [PatchPrefix]
    public static void PatchPrefix(ProceduralWeaponAnimation __instance, float __0, out Vector3? __state)
    {
        __state = null;
        if (__instance._aimSwayStrength > 0f)
        {
            var direction = __instance._aimSwayDirection;
            __state = direction;
            __instance._aimSwayDirection = direction * (__0 * FrameRateFeature.ReferenceFrameRate);
        }
    }

    [PatchFinalizer]
    public static void PatchFinalizer(ProceduralWeaponAnimation __instance, Vector3? __state)
    {
        if (__state != null)
        {
            __instance._aimSwayDirection = __state.Value;
        }
    }
}

public class MountedAimSwayPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.MountedWeaponCamera));
    }

    [PatchPrefix]
    public static void PatchPrefix(ProceduralWeaponAnimation __instance, float __0, out Vector3? __state)
    {
        AimSwayPatch.PatchPrefix(__instance, __0, out __state);
    }

    [PatchFinalizer]
    public static void PatchFinalizer(ProceduralWeaponAnimation __instance, Vector3? __state)
    {
        AimSwayPatch.PatchFinalizer(__instance, __state);
    }
}
