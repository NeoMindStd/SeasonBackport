using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Povodyr.Patches;

// The bots use the fight layers of another boss, and each layer searches for his logic. Squads led by a follower have none
public class BossSearchPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotFollower), nameof(BotFollower.BossFindAction));
    }

    [PatchPrefix]
    private static void PatchPrefix(BotFollower __instance)
    {
        if (!PovodyrRoles.Contains(__instance._owner.Profile.Info.Settings.Role))
        {
            return;
        }

        if (__instance.BossToFollow.GetBossLogic()?.TryCast<BossWedge>() == null)
        {
            __instance.OnBossFindedField = null;
        }
    }
}
