using System.Reflection;
using Comfort.Common;
using EFT.CameraControl;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Wetness.Patches;

public class PrecipitationDisposePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PrecipitationController), nameof(PrecipitationController.Dispose));
    }

    [PatchPostfix]
    public static void PatchPostfix(PrecipitationController __instance)
    {
        SetWettingPatch.Forget(__instance);

        var level = Singleton<LevelSettings>.Instance;
        if (level != null)
        {
            Shader.SetGlobalFloat(PrecipitationController._waterLevel, level.LyingWater);
        }
    }
}

public class SurfaceSnowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PrecipitationController), nameof(PrecipitationController.ApplySurfaceSnow));
    }

    [PatchPrefix]
    public static void PatchPrefix(PrecipitationController __instance, ref bool __0)
    {
        __0 = __0 && __instance._snowFlakes.gameObject.activeInHierarchy;
    }
}
