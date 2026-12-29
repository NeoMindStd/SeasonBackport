using System;
using System.Collections.Generic;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.LeftPlayers;

public class DeletePlayerPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotSpawner), nameof(BotSpawner.DeletePlayer));
    }

    [PatchPostfix]
    public static void PatchPostfix(BotSpawner __instance, Player player)
    {
        UpdateHostilityStatusPatch.Remember(player);
        var groups = new HashSet<IntPtr>();
        foreach (var bot in __instance._bots.BotOwners)
        {
            if (bot == null)
            {
                continue;
            }

            var group = bot.BotsGroup;
            if (group != null && groups.Add(group.Pointer))
            {
                RemoveLeftPlayer(group.BotGroupHostility, player);
            }

            bot.Memory?.DeleteInfoAboutEnemy(player);
        }
    }

    private static void RemoveLeftPlayer(BotGroupHostility hostility, Player player)
    {
        if (hostility == null)
        {
            return;
        }

        if (hostility.Enemies.ContainsKey(player))
        {
            hostility.RemoveEnemyAction(player);
            hostility.Enemies.Remove(player);
        }

        hostility.Warns.Remove(player);
        hostility.Neutrals.Remove(player);
        hostility.Allies.Remove(player);
        hostility.LastHostilityStatus.Remove(player.Id);
    }
}
