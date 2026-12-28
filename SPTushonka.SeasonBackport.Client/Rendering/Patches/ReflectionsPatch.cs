using System.Reflection;
using HarmonyLib;
using RenderStackStructure.SsrStructure;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Rendering.Patches;

public class ReflectionsPatch : ModulePatch
{
    private static readonly int TestTexelSize = Shader.PropertyToID("_TestTexelSize");

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ScreenSpaceReflectionsRenderer), nameof(ScreenSpaceReflectionsRenderer.PreparePropertyBlock));
    }

    [PatchPostfix]
    public static void PatchPostfix(ScreenSpaceReflectionsRenderer __instance)
    {
        __instance._propertyBlock.SetFloat(TestTexelSize, 1f / __instance._size);
    }
}
