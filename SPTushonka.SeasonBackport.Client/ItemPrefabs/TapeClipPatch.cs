using System.Reflection;
using CommonAssets.Scripts.Audio;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.ItemPrefabs;

public class TapeClipPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(AudioTapesCollection), nameof(AudioTapesCollection.GetAudioClip));
    }

    [PatchPrefix]
    public static bool PatchPrefix(string clipName, ref AudioClip __result)
    {
        if (clipName?.StartsWith("sound_info_eol_") != true)
        {
            return true;
        }

        __result = ItemAssets.LoadClip(clipName);
        return false;
    }
}
