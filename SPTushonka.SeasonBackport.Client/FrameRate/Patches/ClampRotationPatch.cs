using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.FrameRate.Patches;

public class ClampRotationPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MovementState), nameof(MovementState.ClampRotation));
    }

    [PatchPrefix]
    public static void PatchPrefix(MovementState __instance, out float? __state)
    {
        var clamp = __instance.RotationSpeedClamp;
        __state = clamp;
        __instance.RotationSpeedClamp = clamp * Time.deltaTime * FrameRateFeature.ReferenceFrameRate;
    }

    [PatchFinalizer]
    public static void PatchFinalizer(MovementState __instance, float? __state)
    {
        if (__state != null)
        {
            __instance.RotationSpeedClamp = __state.Value;
        }
    }
}
