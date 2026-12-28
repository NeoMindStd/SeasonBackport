using System;
using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Winter.Patches;

public class SeasonStartPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SeasonsController), nameof(SeasonsController.Run));
    }

    // All scenes of the map and their plants are loaded by now
    [PatchPrefix]
    public static void PatchPrefix()
    {
        try
        {
            RaidSeason.ChangePlants();
        }
        catch (Exception e)
        {
            WinterFeature.Log.LogError(e);
        }
    }
}
