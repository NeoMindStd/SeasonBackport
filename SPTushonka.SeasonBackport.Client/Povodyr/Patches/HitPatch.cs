using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Povodyr.Patches;

public class HitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.ApplyDamageInfo));
    }

    [PatchPostfix]
    private static void PatchPostfix(Player __instance)
    {
        var bot = __instance.IsAI ? __instance.AIData?.BotOwner : null;
        if (bot != null)
        {
            PovodyrRaid.Find(bot)?.OnGetHit();
        }
    }
}
