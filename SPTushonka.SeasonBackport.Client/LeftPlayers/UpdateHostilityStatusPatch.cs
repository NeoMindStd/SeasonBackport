using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using PlayerList = Il2CppSystem.Collections.Generic.List<EFT.Player>;

namespace SPTushonka.SeasonBackport.LeftPlayers;

public class UpdateHostilityStatusPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotGroupHostility), nameof(BotGroupHostility.UpdateHostilityStatusForAllPlayers));
    }

    [PatchPrefix]
    public static void PatchPrefix(BotGroupHostility __instance, out PlayerList __state)
    {
        __state = null;
        var group = __instance.OwnedGroup;
        if (group._members.Count == 0)
        {
            return;
        }

        var world = Singleton<GameWorld>.Instance;
        var players = world.AllAlivePlayersList;
        var spawner = group.BotGame.BotsController.BotSpawner;
        if (!HasExtractedPlayer(players, spawner))
        {
            return;
        }

        var remaining = new PlayerList();
        foreach (var player in players)
        {
            if (!IsPlayerExtracted(player, spawner))
            {
                remaining.Add(player);
            }
        }

        world.AllAlivePlayersList = remaining;
        __state = players;
    }

    [PatchFinalizer]
    public static void PatchFinalizer(PlayerList __state)
    {
        if (__state != null)
        {
            Singleton<GameWorld>.Instance.AllAlivePlayersList = __state;
        }
    }

    private static bool HasExtractedPlayer(PlayerList players, BotSpawner spawner)
    {
        foreach (var player in players)
        {
            if (IsPlayerExtracted(player, spawner))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsPlayerExtracted(Player player, BotSpawner spawner)
    {
        return !player.IsAI
            && player.HealthController.IsAlive
            && spawner._deletedPlayers.Contains(player.Profile.Id)
            && !spawner._allPlayers.Contains(player);
    }
}
