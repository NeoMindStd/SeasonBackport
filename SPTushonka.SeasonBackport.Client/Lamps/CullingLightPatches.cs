using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Lamps;

public class CullingLightAwakePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CullingLightObject), nameof(CullingLightObject.Awake));
    }

    [PatchPrefix]
    public static void PatchPrefix(CullingLightObject __instance, out float __state)
    {
        __state = __instance._intensityMultiplier;
    }

    [PatchPostfix]
    public static void PatchPostfix(CullingLightObject __instance, float __state)
    {
        __instance._intensityMultiplier = __state;
    }
}

public class CullingLightVisibilityPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CullingLightObject), nameof(CullingLightObject.SetVisibility));
    }

    [PatchPrefix]
    public static void PatchPrefix(CullingLightObject __instance, bool __0, out bool __state)
    {
        __state = __instance._isVisible == __0;
    }

    [PatchPostfix]
    public static void PatchPostfix(CullingLightObject __instance, bool __state)
    {
        if (__state && __instance.isActiveAndEnabled)
        {
            __instance.UpdateIntensity();
        }
    }
}

public class CullingLightUpdatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CullingLightObject), nameof(CullingLightObject.UpdateCullingObject));
    }

    // The game notes the new values before it calls this method
    [PatchPrefix]
    public static bool PatchPrefix(CullingLightObject __instance, out bool __state)
    {
        __state = false;
        if (__instance.isActiveAndEnabled)
        {
            __state = __instance._volumetricLight != null && __instance._light.intensity > 0f;
            return true;
        }

        __instance._lastMultiplier = CullingLightExtensions.NotApplied;
        __instance._lastShadowMultiplier = CullingLightExtensions.NotApplied;
        __instance._lastIntensityMultiplier = CullingLightExtensions.NotApplied;
        return false;
    }

    [PatchPostfix]
    public static void PatchPostfix(CullingLightObject __instance, float __0, bool __state, bool __runOriginal)
    {
        if (!__runOriginal)
        {
            return;
        }

        var intensity = __0 * __instance._intensityMultiplier;
        var flicker = __instance._flicker;
        if (flicker != null && flicker.enabled)
        {
            if (intensity != 0f)
            {
                return;
            }

            __instance._light.intensity = 0f;
        }

        if (__instance._volumetricLight != null && __state != __instance._light.intensity > 0f)
        {
            __instance.CheckVolumetricIntensity();
        }
    }
}

public class CullingLightDisablePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CullingLightObject), nameof(CullingLightObject.OnDisable));
    }

    [PatchPrefix]
    public static void PatchPrefix(CullingLightObject __instance, out float __state)
    {
        __state = __instance._intensityMultiplier;
    }

    [PatchPostfix]
    public static void PatchPostfix(CullingLightObject __instance, float __state)
    {
        __instance._intensityMultiplier = __state;
        var flicker = __instance._flicker;
        if (flicker == null || !flicker.enabled)
        {
            __instance.CheckVolumetricIntensity();
        }
    }
}
