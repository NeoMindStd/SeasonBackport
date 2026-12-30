using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Soldiers.Patches;

// The game picks the boss logic by role and has none for these. The bots have the role of a raider during the call
public class SoldierBossLogicPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotBoss), nameof(BotBoss.Activate));
    }

    [PatchPrefix]
    private static void PatchPrefix(BotBoss __instance, out WildSpawnType __state)
    {
        var settings = __instance._owner.Profile.Info.Settings;
        __state = settings.Role;
        if (SoldierRoles.Contains(__state))
        {
            settings.Role = WildSpawnType.pmcBot;
        }
    }

    [PatchFinalizer]
    private static void PatchFinalizer(BotBoss __instance, WildSpawnType __state)
    {
        if (SoldierRoles.Contains(__state))
        {
            __instance._owner.Profile.Info.Settings.Role = __state;
        }
    }
}
