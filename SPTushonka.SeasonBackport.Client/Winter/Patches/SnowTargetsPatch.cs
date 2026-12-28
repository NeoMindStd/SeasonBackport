using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;
using SnowCoverRenderer = RenderStackStructure.SnowStructure.SnowRenderer;

namespace SPTushonka.SeasonBackport.Winter.Patches;

public class SnowTargetsPatch : ModulePatch
{
    private static readonly int OcclusionSoftness = Shader.PropertyToID("_OcclusionSoftness");
    private static readonly int EdgeNoise = Shader.PropertyToID("_EdgeNoise");
    private static readonly int EdgeNoiseScale = Shader.PropertyToID("_EdgeNoiseScale");
    private static readonly int EdgeBreakup = Shader.PropertyToID("_EdgeBreakup");

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SnowCoverRenderer), nameof(SnowCoverRenderer.UpdateTargets));
    }

    // The snow shader reads these values and the game's own code never sets them
    [PatchPostfix]
    public static void PatchPostfix(SnowCoverRenderer __instance)
    {
        var material = __instance._material;
        material.SetFloat(OcclusionSoftness, 0.35f);
        material.SetFloat(EdgeNoise, 0.25f);
        material.SetFloat(EdgeNoiseScale, 10f);
        material.SetFloat(EdgeBreakup, 0.01f);
    }
}
