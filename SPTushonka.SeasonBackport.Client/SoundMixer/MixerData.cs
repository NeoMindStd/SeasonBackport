using System;
using System.Runtime.InteropServices;
using BepInEx.Logging;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;
using UnityEngine.Audio;

namespace SPTushonka.SeasonBackport.SoundMixer;

// Effects can't be added to a loaded mixer, and sources and other mods hold references to the groups of the game's mixer.
// So that mixer stays and gets the data of 1.4's, which has all of its groups, effects and exposed names.
internal static class MixerData
{
    private const int DataOffset = 0x80;
    private const int RuntimeOffset = 0x88;
    private const int EffectCountOffset = 0x18;
    private const int GroupCount = 90;
    private const int EffectCount = 192;
    private const int NewGroupCount = 94;
    private const int NewEffectCount = 204;

    public static bool Replace(PrefabBundle bundle, ManualLogSource logger)
    {
        var donor = bundle.Load<AudioMixer>("mastermixer");
        if (donor == null)
        {
            return false;
        }

        var mixer = Resources.Load<AudioMixer>("audio/mastermixer");
        var isReplaced = IsUnused(mixer, GroupCount, EffectCount) && IsUnused(donor, NewGroupCount, NewEffectCount);
        if (isReplaced)
        {
            var data = Marshal.ReadIntPtr(mixer.m_CachedPtr, DataOffset);
            Marshal.WriteIntPtr(mixer.m_CachedPtr, DataOffset, Marshal.ReadIntPtr(donor.m_CachedPtr, DataOffset));
            Marshal.WriteIntPtr(donor.m_CachedPtr, DataOffset, data);
            // The engine would read the old data again after unloading the mixer
            mixer.hideFlags = HideFlags.DontUnloadUnusedAsset;
        }
        else
        {
            logger.LogError("the sound mixer is not the expected one, the echo in the acid gas stays brighter");
        }

        bundle.Close();
        return isReplaced;
    }

    // The engine builds the running mixer from the data on first use and needs the same data to take it down
    private static bool IsUnused(AudioMixer mixer, int groups, int effects)
    {
        var data = Marshal.ReadIntPtr(mixer.m_CachedPtr, DataOffset);
        return data != IntPtr.Zero
            && Marshal.ReadIntPtr(mixer.m_CachedPtr, RuntimeOffset) == IntPtr.Zero
            && Marshal.ReadInt32(data) == groups
            && Marshal.ReadInt32(data, EffectCountOffset) == effects;
    }
}
