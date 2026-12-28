using System.Reflection;
using Dissonance;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.ChangedScenes.Patches;

public class VoiceSourcePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DissonanceComms), nameof(DissonanceComms.Initialize));
    }

    [PatchPrefix]
    public static void PatchPrefix(DissonanceComms __instance)
    {
        var prefab = __instance.PlaybackPrefab;
        if (prefab != null)
        {
            prefab.GetComponent<AudioSource>().outputAudioMixerGroup = null;
        }
    }
}
