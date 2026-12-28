using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.SoundBanks;

public class SoundBankLoadPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SoundBank), nameof(SoundBank.LoadAudioData));
    }

    // The game only counts the first user, so the first one to leave unloads the clips of all others
    [PatchPrefix]
    public static bool PatchPrefix(SoundBank __instance)
    {
        var users = __instance._loadRefs;
        if (users <= 0)
        {
            return true;
        }

        __instance._loadRefs = users + 1;
        return false;
    }
}

public class SoundBankUnloadPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SoundBank), nameof(SoundBank.UnloadAudioData));
    }

    [PatchPrefix]
    public static bool PatchPrefix(SoundBank __instance)
    {
        return __instance._loadRefs != 0;
    }
}
