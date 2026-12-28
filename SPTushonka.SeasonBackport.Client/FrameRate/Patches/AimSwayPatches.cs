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
    public static void PatchPrefix(ProceduralWeaponAnimation __instance, float __0, out Vector3 __state)
    {
        __state = default;
        if (__instance._aimSwayStrength > 0f)
        {
            __state = __instance._aimSwayDirection;
            __instance._aimSwayDirection = __state * (__0 * FrameRateFeature.ReferenceFrameRate);
        }
    }

    [PatchPostfix]
    public static void PatchPostfix(ProceduralWeaponAnimation __instance, Vector3 __state)
    {
        if (__instance._aimSwayStrength > 0f)
        {
            __instance._aimSwayDirection = __state;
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
    public static void PatchPrefix(ProceduralWeaponAnimation __instance, float __0, out Vector3 __state)
    {
        AimSwayPatch.PatchPrefix(__instance, __0, out __state);
    }

    [PatchPostfix]
    public static void PatchPostfix(ProceduralWeaponAnimation __instance, Vector3 __state)
    {
        AimSwayPatch.PatchPostfix(__instance, __state);
    }
}
