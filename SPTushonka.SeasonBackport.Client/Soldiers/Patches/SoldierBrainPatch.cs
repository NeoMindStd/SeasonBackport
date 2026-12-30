using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Soldiers.Patches;

// The game picks the brain by role and has none for these. The bots have the role of a raider during the call
public class SoldierBrainPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(StandartBotBrain), nameof(StandartBotBrain.Activate));
    }

    [PatchPrefix]
    private static void PatchPrefix(StandartBotBrain __instance, out WildSpawnType __state)
    {
        var settings = __instance._owner.Profile.Info.Settings;
        __state = settings.Role;
        if (SoldierRoles.Contains(__state))
        {
            settings.Role = WildSpawnType.pmcBot;
        }
    }

    [PatchFinalizer]
    [HarmonyPriority(Priority.First)]
    private static void PatchFinalizer(StandartBotBrain __instance, WildSpawnType __state)
    {
        if (SoldierRoles.Contains(__state))
        {
            __instance._owner.Profile.Info.Settings.Role = __state;
        }
    }
}
