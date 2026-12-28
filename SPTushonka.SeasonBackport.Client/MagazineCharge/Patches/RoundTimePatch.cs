using System;
using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using LoadMagazineProcess = EFT.Player.PlayerInventoryController.LoadMagazineProcess;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class RoundTimePatch : ModulePatch
{
    private const float FirstRoundFactor = 0.36f;

    protected override MethodBase GetTargetMethod()
    {
        // Runs before every wait between two rounds. The local function has no name of its own in the interop assembly
        return AccessTools.Method(typeof(LoadMagazineProcess), nameof(LoadMagazineProcess.Method_Private_Task_0));
    }

    [PatchPrefix]
    public static void Prefix(LoadMagazineProcess __instance, out float __state)
    {
        if (__instance._elite)
        {
            var shortest = __instance._loadOneAmmoSpeed * MagazineAnimations.EliteMinFactor;
            __instance._cooldown = Math.Max(__instance._cooldown, shortest);
        }

        __state = __instance._cooldown;
        if (MagazineCharger.TakeFirstRound(__instance._inventoryController))
        {
            __instance._cooldown *= FirstRoundFactor;
        }
    }

    [PatchPostfix]
    public static void Postfix(LoadMagazineProcess __instance, float __state)
    {
        __instance._cooldown = __state;
    }
}
