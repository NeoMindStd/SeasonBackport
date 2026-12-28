using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Povodyr.Patches;

// The game picks the brain by role and has none for these. The bots have the role of another boss during the call
public class BrainPatch : ModulePatch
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
        if (PovodyrRoles.Contains(__state))
        {
            settings.Role = WildSpawnType.bossWedgeLab;
        }
    }

    [PatchPostfix]
    [HarmonyPriority(Priority.First)]
    private static void PatchPostfix(StandartBotBrain __instance, WildSpawnType __state)
    {
        if (!PovodyrRoles.Contains(__state))
        {
            return;
        }

        __instance._owner.Profile.Info.Settings.Role = __state;
        PovodyrRaid.AddBot(__instance._owner, __instance.BaseBrain);
    }
}
