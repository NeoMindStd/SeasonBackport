using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class LoadSoundPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GUISounds), nameof(GUISounds.PlayUILoadSound));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return !MagazineCharger.HasOwnSounds;
    }
}

internal class UnloadSoundPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GUISounds), nameof(GUISounds.PlayUIUnloadSound));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return !MagazineCharger.HasOwnSounds;
    }
}
