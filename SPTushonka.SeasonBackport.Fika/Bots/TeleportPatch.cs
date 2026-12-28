using System.Reflection;
using Fika.Core.Main.Players;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Fika.Bots;

internal class TeleportPatch : ModulePatch
{
    // The game also teleports bots to correct their position a little
    private const float MinDistance = 5f;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotMover), nameof(BotMover.Teleport));
    }

    [PatchPrefix]
    public static void Prefix(BotMover __instance, out Vector3 __state)
    {
        __state = __instance._owner.GetPlayer.Position;
    }

    [PatchPostfix]
    public static void Postfix(BotMover __instance, Vector3 __state)
    {
        if (__instance._owner.GetPlayer is FikaBot bot && (bot.Position - __state).sqrMagnitude > MinDistance * MinDistance)
        {
            BotJumpSync.Send(bot);
        }
    }
}
