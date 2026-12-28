using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Bots.Doors;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Bots.Patches;

public class BotCoversPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotVoxelesPersonalData), nameof(BotVoxelesPersonalData.Activate));
    }

    [PatchPrefix]
    public static void PatchPrefix(BotVoxelesPersonalData __instance, AICoversData data)
    {
        CoverLists.Request(data._cache, __instance._owner.Id);
    }
}

public class BotsUpdatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotsController), nameof(BotsController.UpdateByUnity));
    }

    [PatchPrefix]
    public static void PatchPrefix()
    {
        DoorOpenerState.FrameTime = Time.time;
    }

    [PatchPostfix]
    public static void PatchPostfix(BotsController __instance)
    {
        if (CoverLists.ArePending && __instance.CoversData != null)
        {
            CoverLists.PrepareNext(__instance.CoversData._cache);
        }
    }
}
