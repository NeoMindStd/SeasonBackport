using System;
using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using LoadMagazineProcess = EFT.Player.PlayerInventoryController.LoadMagazineProcess;
using UnloadMagazineProcess = EFT.Player.PlayerInventoryController.UnloadMagazineProcess;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

public class LoadWaitPatch : ModulePatch
{
    private const float FirstRoundFactor = 0.36f;

    protected override MethodBase GetTargetMethod()
    {
        // Runs before every wait between two rounds. The local function has no name of its own in the interop assembly
        return AccessTools.Method(typeof(LoadMagazineProcess), nameof(LoadMagazineProcess.Method_Private_Task_0));
    }

    [PatchPrefix]
    public static void PatchPrefix(LoadMagazineProcess __instance, out float __state)
    {
        __state = GetRoundTime(__instance);
        __instance._cooldown = MagazineProcess.IsFirstRound(__instance._inventoryController) ? __state * FirstRoundFactor : __state;
    }

    [PatchPostfix]
    public static void PatchPostfix(LoadMagazineProcess __instance, float __state)
    {
        __instance._cooldown = __state;
        MagazineProcess.OnRoundWait(__instance._inventoryController, () => GetRoundTime(__instance));
    }

    private static float GetRoundTime(LoadMagazineProcess process)
    {
        return process._elite
            ? Math.Max(process._cooldown, process._loadOneAmmoSpeed * MagazineAnimations.EliteMinFactor)
            : process._cooldown;
    }
}

public class UnloadWaitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(UnloadMagazineProcess), nameof(UnloadMagazineProcess.Method_Private_Task_0));
    }

    [PatchPrefix]
    public static void PatchPrefix(UnloadMagazineProcess __instance)
    {
        __instance._cooldown = GetRoundTime(__instance);
    }

    [PatchPostfix]
    public static void PatchPostfix(UnloadMagazineProcess __instance)
    {
        MagazineProcess.OnRoundWait(__instance._inventoryController, () => GetRoundTime(__instance));
    }

    private static float GetRoundTime(UnloadMagazineProcess process)
    {
        return process._elite
            ? Math.Max(process._cooldown, process._loadOneAmmoSpeed * MagazineAnimations.EliteMinFactor)
            : process._cooldown;
    }
}
