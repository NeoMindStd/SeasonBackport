using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Bushes;

public class BushEnterPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TreeInteractive), nameof(TreeInteractive.OnTriggerEnter));
    }

    [PatchPostfix]
    public static void PatchPostfix(TreeInteractive __instance, Collider __0)
    {
        if (__instance._enteredPlayers.ContainsKey(__0) && Singleton<GameWorld>.Instance.GetAlivePlayerBridgeByCollider(__0) != null)
        {
            BushVisits.Add(__instance, __0);
        }
    }
}

public class BushExitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TreeInteractive), nameof(TreeInteractive.OnTriggerExit));
    }

    [PatchPrefix]
    public static bool PatchPrefix(TreeInteractive __instance, Collider __0)
    {
        return !__instance._enteredPlayers.ContainsKey(__0) || BushVisits.RemoveLast(__instance, __0);
    }
}

public class BushRaidEndPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Dispose));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        BushVisits.Clear();
    }
}
