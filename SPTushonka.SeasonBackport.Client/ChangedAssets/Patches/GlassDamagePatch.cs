using System.Reflection;
using HarmonyLib;
using RenderStackStructure.ImageEffects.VisorEffectStructure;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.ChangedAssets.Patches;

public class GlassDamagePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(VisorEffectProfile), nameof(VisorEffectProfile.CreateInternal));
    }

    [PatchPrefix]
    public static void PatchPrefix(VisorEffectProfile __instance)
    {
        var material = __instance._glassDamageMaterial;
        if (material != null && material.mainTexture != null)
        {
            material.mainTexture.wrapMode = TextureWrapMode.Clamp;
        }
    }
}
