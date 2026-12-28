using System.Reflection;
using EFT.Weather;
using HarmonyLib;
using RenderStackStructure.DetailsStructure;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Grass;

public class GrassShaderPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DetailDraw), nameof(DetailDraw.CreateMaterial));
    }

    [PatchPrefix]
    public static void PatchPrefix(ref Shader __0, string __2)
    {
        __0 = GrassWaves.GetShader(__0, __2);
    }
}

public class GrassWavePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(WeatherControllerRs), nameof(WeatherControllerRs.LateUpdate));
    }

    [PatchPostfix]
    public static void PatchPostfix(WeatherControllerRs __instance)
    {
        var weather = __instance.WeatherCurve;
        if (weather != null)
        {
            GrassWaves.Update(weather.Wind);
        }
    }
}

public class GrassWaveEndPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(WeatherControllerRs), nameof(WeatherControllerRs.Dispose));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        GrassWaves.Stop();
    }
}
