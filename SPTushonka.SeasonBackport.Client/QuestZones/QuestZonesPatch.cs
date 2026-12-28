using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.QuestZones;

public class QuestZonesPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.OnGameStarted));
    }

    [PatchPostfix]
    public static void PatchPostfix(GameWorld __instance)
    {
        // Talks with a trader run in a world without a location
        if (__instance.LocationId != null)
        {
            QuestZonesFeature.Create(__instance.LocationId);
        }
    }
}
