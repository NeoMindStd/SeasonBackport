using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Winter.Patches;

public class DecorationsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(RunddansController), nameof(RunddansController.ToggleEventEnvironment));
    }

    // A raid without an event hides the decorations here
    [PatchPrefix]
    public static bool PatchPrefix(bool __0)
    {
        if (__0 || !RaidSeason.IsWinter)
        {
            return true;
        }

        KolotunController.ToggleEventEnvironment(true);
        return false;
    }
}
