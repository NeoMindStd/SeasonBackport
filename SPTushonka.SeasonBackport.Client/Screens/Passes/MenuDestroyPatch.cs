using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class MenuDestroyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TarkovApplication), nameof(TarkovApplication.DestroyMenuUIAndInvalidateMenuLoad));
    }

    // Unity keeps the pictures of a destroyed screen in memory while a field still points to it
    [PatchPostfix]
    public static void PatchPostfix()
    {
        PassHub.Clear();
        SeasonScreens.Clear();
        RewardTiles.Clear();
    }
}
