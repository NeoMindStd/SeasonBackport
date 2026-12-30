using System.Reflection;
using Audio.ReverbSubsystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.AmbientSounds.Patches;

// The sources still hold the clips of the last shot when the game copies them to the reverb
public class ReverbClipPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ReverbSuperSource), nameof(ReverbSuperSource.PrepareScheduledPlayback));
    }

    [PatchPostfix]
    public static void PatchPostfix(ReverbSuperSource __instance, AudioClip clip1, AudioClip clip2)
    {
        __instance._reverbSourceA.clip = clip1;
        __instance._reverbSourceB.clip = clip2;
    }
}
