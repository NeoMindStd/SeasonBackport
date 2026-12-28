using System;
using System.Reflection;
using HarmonyLib;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Winter.Patches;

public class RenderStackInitializePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(RenderStackInstance), nameof(RenderStackInstance.Initialize));
    }

    [PatchPrefix]
    public static void PatchPrefix(Profile profile)
    {
        try
        {
            RaidSeason.Begin(profile);
        }
        catch (Exception e)
        {
            WinterFeature.Log.LogError(e);
        }
    }
}
