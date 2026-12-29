using System.Reflection;
using EFT.CameraControl;
using HarmonyLib;
using RenderStackStructure.ScopeMaskRenderingStructure;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Rendering.Patches;

public class ScopeLensPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ScopeOverlayRenderer), nameof(ScopeOverlayRenderer.RecordLens));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ScopeOverlayRenderer __instance)
    {
        ScopeLens.Record(__instance);
        return false;
    }
}

public class ScopeLensEndPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ScopeOverlayRenderer), nameof(ScopeOverlayRenderer.Dispose));
    }

    [PatchPostfix]
    public static void PatchPostfix(ScopeOverlayRenderer __instance)
    {
        ScopeLens.Release(__instance);
    }
}

public class OpticGlassPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(OpticSight), nameof(OpticSight.Awake));
    }

    // Item bundles point at the glass shader of the game, which draws the glass over a thermal image
    [PatchPostfix]
    public static void PatchPostfix(OpticSight __instance)
    {
        RenderProfile.ChangeGlass(__instance.Material);
    }
}

public class ScopeGlassPatch : ModulePatch
{
    private const int GlassQueue = 3200;
    private const int GlassQueueBeforeLens = 2999;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ScopePrefabCache), nameof(ScopePrefabCache.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(ScopePrefabCache __instance)
    {
        foreach (var renderer in __instance.GetComponentsInChildren<Renderer>(true))
        {
            foreach (var material in renderer.sharedMaterials)
            {
                if (material != null && material.renderQueue == GlassQueue)
                {
                    material.renderQueue = GlassQueueBeforeLens;
                }
            }
        }
    }
}

public class DecorLensPatch : ModulePatch
{
    private static readonly int DecorLensOnly = Shader.PropertyToID("_DecorLensOnly");

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(OpticSight), nameof(OpticSight.ApplyLensSwitch));
    }

    [PatchPostfix]
    public static void PatchPostfix(OpticSight __instance)
    {
        var lens = __instance.LensRenderer;
        var values = __instance._lensPropertyBlock;
        if (lens == null || values == null)
        {
            return;
        }

        var isDecorLensOnly = !__instance._hasCameraFeed && __instance.DecorLensRenderer != null;
        values.SetFloat(DecorLensOnly, isDecorLensOnly ? 1f : 0f);
        lens.SetPropertyBlock(values);
    }
}

public class CollimatorEnabledPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CameraManagerRs), nameof(CameraManagerRs.OpticCameraManagerOnCollimatorEnabled));
    }

    // The scope overlay no longer draws red dots, CrosshairEffect does
    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return false;
    }
}

public class CollimatorDisabledPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CameraManagerRs), nameof(CameraManagerRs.OpticCameraManagerOnCollimatorDisabled));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return false;
    }
}

public class CollimatorUpdatedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CameraManagerRs), nameof(CameraManagerRs.OpticCameraManagerOnCollimatorUpdated));
    }

    [PatchPrefix]
    public static bool PatchPrefix(CameraManagerRs __instance)
    {
        return !IsAimingThroughOptic(__instance);
    }

    private static bool IsAimingThroughOptic(CameraManagerRs cameras)
    {
        var sight = cameras._opticCameraManager.CurrentOpticSight;
        if (sight == null || !sight.isActiveAndEnabled)
        {
            return false;
        }

        var weapon = cameras._opticSightSource;
        if (weapon == null || weapon.ScopeAimTransforms.Count == 0)
        {
            return false;
        }

        var scope = weapon.CurrentScope;
        return scope != null && scope.UsesOpticCamera;
    }
}
