using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.BotSounds.Patches;

public class ShouldSayPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.ShouldSay));
    }

    [PatchPrefix]
    public static bool PatchPrefix(Player __0)
    {
        var data = __0.AIData;
        if (data == null || !data.IsAI)
        {
            return true;
        }

        var bot = data.BotOwner;
        return bot != null && bot.BotTalk != null && bot.BotsGroup != null;
    }
}
