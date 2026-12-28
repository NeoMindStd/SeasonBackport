using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class KeepChargeRunningPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player.PlayerInventoryController), nameof(Player.PlayerInventoryController.StopProcesses));
    }

    [PatchPrefix]
    public static bool Prefix(Player.PlayerInventoryController __instance)
    {
        if (!MagazineCharger.HasOwnSounds || !MagazineCharger.Owns(__instance))
        {
            return true;
        }

        __instance._checkMagazineProcess?.Proceed();
        return false;
    }
}
