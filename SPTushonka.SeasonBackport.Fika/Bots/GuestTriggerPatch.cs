using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using Fika.Core.Main.Players;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Povodyr;

namespace SPTushonka.SeasonBackport.Fika.Bots;

internal class GuestTriggerPatch : ModulePatch
{
    private static bool _runsBoss;

    public static void OnRaidStarted(bool isServer)
    {
        _runsBoss =
            isServer && string.Equals(Singleton<GameWorld>.Instance.LocationId, PovodyrRaid.LocationId, StringComparison.OrdinalIgnoreCase);
    }

    public static void Reset()
    {
        _runsBoss = false;
    }

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(FikaPlayer), nameof(FikaPlayer.UpdateTriggerColliderSearcher));
    }

    // The boss areas only see players who count as close to the camera, and guests are often far from the host's
    [PatchPrefix]
    public static void Prefix(FikaPlayer __instance, ref bool isCloseToCamera)
    {
        if (_runsBoss && __instance is ObservedPlayer && !__instance.IsObservedAI)
        {
            isCloseToCamera = true;
        }
    }
}
