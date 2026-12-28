using System.Reflection;
using DeferredDecals;
using EFT.Ballistics;
using HarmonyLib;
using RenderStackStructure.Core;
using RenderStackStructure.DecalsStructure;
using SPTushonka.Reflection.Patching;
using Systems.Effects;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Rendering.Patches;

public class DecalsCreatedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DecalsProfile), nameof(DecalsProfile.CreateInternal));
    }

    [PatchPostfix]
    public static void PatchPostfix(Decals __result)
    {
        ImpactDecals.Add(__result);
    }
}

public class DecalsUpdatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Decals), nameof(Decals.LateUpdate));
    }

    [PatchPostfix]
    public static void PatchPostfix(Decals __instance)
    {
        ImpactDecals.Update(__instance);
    }
}

public class DecalsEndPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Decals), nameof(Decals.Dispose));
    }

    [PatchPostfix]
    public static void PatchPostfix(Decals __instance)
    {
        ImpactDecals.Remove(__instance);
    }
}

public class DecalsCameraPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Decals), nameof(Decals.CreateRenderer));
    }

    [PatchPostfix]
    public static void PatchPostfix(Decals __instance, IFeatureRenderer __result)
    {
        var renderer = __result.TryCast<DecalsRenderer>();
        if (renderer != null)
        {
            ImpactDecals.AddRenderer(__instance, renderer);
        }
    }
}

public class DecalsRenderPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DecalsRenderer), nameof(DecalsRenderer.Render));
    }

    [PatchPostfix]
    public static void PatchPostfix(DecalsRenderer __instance)
    {
        if (ImpactDecals.TryGetRenderer(__instance, out var renderer))
        {
            renderer.Render();
        }
    }
}

public class DecalsInvalidatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DecalsRenderer), nameof(DecalsRenderer.Invalidate));
    }

    [PatchPostfix]
    public static void PatchPostfix(DecalsRenderer __instance)
    {
        if (ImpactDecals.TryGetRenderer(__instance, out var renderer))
        {
            renderer.Invalidate();
        }
    }
}

public class DecalsCameraEndPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DecalsRenderer), nameof(DecalsRenderer.Dispose));
    }

    [PatchPostfix]
    public static void PatchPostfix(DecalsRenderer __instance)
    {
        ImpactDecals.RemoveRenderer(__instance);
    }
}

public class OldDecalsStartPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DeferredDecalRenderer), nameof(DeferredDecalRenderer.Awake));
    }

    // Without its pool of decals the old renderer skips every camera
    [PatchPostfix]
    public static void PatchPostfix(DeferredDecalRenderer __instance)
    {
        __instance.DestroyDynamicDecals();
    }
}

public class OldDecalsImpactPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(DeferredDecalRenderer),
            nameof(DeferredDecalRenderer.DrawDecal),
            [typeof(Vector3), typeof(Vector3), typeof(BallisticCollider), typeof(bool)]
        );
    }

    [PatchPrefix]
    public static bool PatchPrefix(Vector3 position, Vector3 normal, BallisticCollider hitCollider, bool isGrenade)
    {
        DynamicDecalsManager.AddImpact(position, normal, hitCollider, isGrenade);
        return false;
    }
}

public class OldDecalsEnvironmentBloodPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DeferredDecalRenderer), nameof(DeferredDecalRenderer.EmitBloodOnEnvironment));
    }

    [PatchPrefix]
    public static bool PatchPrefix(Vector3 position, Vector3 normal)
    {
        DynamicDecalsManager.AddEnvironmentBlood(position, normal);
        return false;
    }
}

public class OldDecalsBleedingPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DeferredDecalRenderer), nameof(DeferredDecalRenderer.EmitBleeding));
    }

    [PatchPrefix]
    public static bool PatchPrefix(Vector3 position, Vector3 normal)
    {
        DynamicDecalsManager.AddBleeding(position, normal);
        return false;
    }
}

public class OldDecalsClearPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DeferredDecalRenderer), nameof(DeferredDecalRenderer.Clear));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        DynamicDecalsManager.Clear();
        return false;
    }
}
