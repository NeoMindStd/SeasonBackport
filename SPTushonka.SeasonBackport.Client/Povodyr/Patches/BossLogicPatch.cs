using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Povodyr.Patches;

// The game picks the boss logic by role and has none for this one. The boss has the role of another boss during the call
public class BossLogicPatch : ModulePatch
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
        if (__state == PovodyrRoles.Boss)
        {
            settings.Role = WildSpawnType.bossWedgeLab;
        }
    }

    [PatchPostfix]
    private static void PatchPostfix(BotBoss __instance, WildSpawnType __state)
    {
        if (__state == PovodyrRoles.Boss)
        {
            __instance._owner.Profile.Info.Settings.Role = __state;
            __instance.BossLogic.Cast<BossWedge>()._useCheatVision = true;
        }
    }
}
