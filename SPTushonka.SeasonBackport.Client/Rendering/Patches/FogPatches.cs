using System.Reflection;
using HarmonyLib;
using RenderStackStructure.PbrSkyStructure;
using RenderStackStructure.ScatteringStructure;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Rendering.Patches;

public class FogTargetsPatch : ModulePatch
{
    private const float LightenStrength = 0.65f;
    private const float SkyAmbientStrength = 0.75f;
    private const int TextureWidth = 64;
    private const int TextureHeight = 36;

    private static readonly int ScatteringTexture = Shader.PropertyToID("_ScatteringTex");
    private static readonly int FogLightenWeight = Shader.PropertyToID("_FogLightenWeight");
    private static readonly int FogSkyAmbientStrength = Shader.PropertyToID("_FogSkyAmbientStrength");

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ScatteringRenderer), nameof(ScatteringRenderer.ResetTargets));
    }

    // The game sets the global texture only after the pass that reads it, so the material gets its own
    [PatchPostfix]
    public static void PatchPostfix(ScatteringRenderer __instance)
    {
        var texture = __instance._scatteringTexture;
        texture.Release();
        texture.width = TextureWidth;
        texture.height = TextureHeight;
        texture.filterMode = FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        texture.Create();

        // The indoor fog of End of the Line turns both off
        var indoor = __instance._profile._indoorFog;
        var material = __instance._material;
        material.SetTexture(ScatteringTexture, texture);
        material.SetFloat(FogLightenWeight, indoor ? 0f : LightenStrength);
        material.SetFloat(FogSkyAmbientStrength, indoor ? 0f : SkyAmbientStrength);
    }
}

public class FogEndPatch : ModulePatch
{
    private static readonly int Density = Shader.PropertyToID("_Density");
    private static readonly int ScatteringTexture = Shader.PropertyToID("_ScatteringTex");

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Scattering), nameof(Scattering.Dispose));
    }

    // Reflections read the fog too and would keep that of the last map
    [PatchPostfix]
    public static void PatchPostfix()
    {
        Shader.SetGlobalVector(Density, Vector4.zero);
        Shader.SetGlobalTexture(ScatteringTexture, null);
    }
}

public class SkyLightPatch : ModulePatch
{
    internal static readonly int SkyLightColor = Shader.PropertyToID("_SkyLightColor");

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SkyVolumeValues), nameof(SkyVolumeValues.ApplyLightColor));
    }

    // Maps with a static sky use the light colour itself, DaySkyLightPatch runs later in the frame
    [PatchPostfix]
    public static void PatchPostfix(Color __result)
    {
        Shader.SetGlobalVector(SkyLightColor, __result);
    }
}

public class DaySkyLightPatch : ModulePatch
{
    private const float Twilight = 0.1f;
    private const float TwilightRange = 0.05f;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PbrSky), nameof(PbrSky.LateUpdate));
    }

    [PatchPostfix]
    public static void PatchPostfix(PbrSky __instance)
    {
        var sky = __instance._sky;
        var twilight = Mathf.Abs(__instance._colorValues.LerpValue - Twilight) / TwilightRange;
        var intensity = Mathf.SmoothStep(0f, 1f, twilight) * sky.SunIntensity._current;
        Shader.SetGlobalVector(SkyLightPatch.SkyLightColor, sky.SunColor._current * intensity);
    }
}
