using System.Collections.Generic;
using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using PlayerList = Il2CppSystem.Collections.Generic.List<EFT.Player>;
using Players = Il2CppSystem.Collections.Generic.IEnumerable<EFT.Player>;

namespace SPTushonka.SeasonBackport.LeftPlayers;

public class UpdateHostilityStatusPatch : ModulePatch
{
    private static readonly List<string> _leftIds = [];
    private static PlayerList _remaining;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotGroupHostility), nameof(BotGroupHostility.UpdateHostilityStatusForAllPlayers));
    }

    [PatchPrefix]
    public static void PatchPrefix(BotGroupHostility __instance, out PlayerList __state)
    {
        __state = null;
        if (_leftIds.Count == 0)
        {
            return;
        }

        var group = __instance.OwnedGroup;
        if (group._members.Count == 0)
        {
            return;
        }

        var world = Singleton<GameWorld>.Instance;
        var spawner = group.BotGame.BotsController.BotSpawner;
        foreach (var id in _leftIds)
        {
            var player = world.GetAlivePlayerByProfileID(id);
            if (player == null || !IsPlayerExtracted(player, spawner))
            {
                continue;
            }

            if (__state == null)
            {
                __state = world.AllAlivePlayersList;
                _remaining ??= new PlayerList();
                _remaining.AddRange(__state.Cast<Players>());
            }

            _remaining.Remove(player);
        }

        if (__state != null)
        {
            world.AllAlivePlayersList = _remaining;
        }
    }

    [PatchFinalizer]
    public static void PatchFinalizer(PlayerList __state)
    {
        if (__state != null)
        {
            Singleton<GameWorld>.Instance.AllAlivePlayersList = __state;
            _remaining.Clear();
        }
    }

    internal static void Remember(Player player)
    {
        if (!player.IsAI && !_leftIds.Contains(player.ProfileId))
        {
            _leftIds.Add(player.ProfileId);
        }
    }

    internal static void Clear()
    {
        _leftIds.Clear();
    }

    private static bool IsPlayerExtracted(Player player, BotSpawner spawner)
    {
        return !player.IsAI
            && player.HealthController.IsAlive
            && spawner._deletedPlayers.Contains(player.Profile.Id)
            && !spawner._allPlayers.Contains(player);
    }
}
