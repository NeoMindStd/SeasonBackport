using System;
using System.Reflection;
using Comfort.Common;
using EFT.Settings;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Trees;

public class TreeMotionVectorModePatch : ModulePatch
{
    private static readonly int WindCalculated = Shader.PropertyToID("_WindCalculated");

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.PropertyGetter(typeof(LevelSettings), nameof(LevelSettings.isTaaHighEnabled));
    }

    [PatchPostfix]
    public static void PatchPostfix(ref bool __result)
    {
        __result = __result && !IsWindOnGraphicsCard();
    }

    internal static bool NeedsMotionVectors()
    {
        if (IsWindOnGraphicsCard())
        {
            return false;
        }

        var graphics = Singleton<SettingsManager>.Instance.Graphics.Settings;
        return graphics.IsTaaHigh() || graphics.IsDLSSEnabled();
    }

    private static bool IsWindOnGraphicsCard()
    {
        return Shader.GetGlobalFloat(WindCalculated) > 0f;
    }
}

public class TreeMotionVectorSetPatch : ModulePatch
{
    private static IntPtr _level;
    private static bool _hasMotionVectors;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LevelSettings), nameof(LevelSettings.SetMotionVectorsToAllTree));
    }

    [PatchPostfix]
    public static void PatchPostfix(LevelSettings __instance)
    {
        _level = __instance.Pointer;
        _hasMotionVectors = TreeMotionVectorModePatch.NeedsMotionVectors();
    }

    internal static bool IsOutdated(LevelSettings level)
    {
        return _level == level.Pointer && _hasMotionVectors != TreeMotionVectorModePatch.NeedsMotionVectors();
    }
}

public class TreeMotionVectorUpdatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LevelSettings), nameof(LevelSettings.OnPreCullCallback));
    }

    // The game only looks again when the player changes TAA, but the wind and DLSS change it too
    [PatchPrefix]
    public static void PatchPrefix(LevelSettings __instance)
    {
        if (TreeMotionVectorSetPatch.IsOutdated(__instance))
        {
            __instance.SetMotionVectorsToAllTree();
        }
    }
}
