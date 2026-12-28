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
    public static void PatchPrefix(MovementState __instance, out float __state)
    {
        __state = __instance.RotationSpeedClamp;
        __instance.RotationSpeedClamp = __state * Time.deltaTime * FrameRateFeature.ReferenceFrameRate;
    }

    [PatchPostfix]
    public static void PatchPostfix(MovementState __instance, float __state)
    {
        __instance.RotationSpeedClamp = __state;
    }
}
