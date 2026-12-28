using System;
using System.Reflection;
using Comfort.Common;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Winter;

namespace SPTushonka.SeasonBackport.ChangedScenes.Patches;

public class TraderRoomPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SeasonsEnvironmentController), nameof(SeasonsEnvironmentController.SetSeason));
    }

    // Raids set their season here too
    [PatchPrefix]
    public static void PatchPrefix()
    {
        if (Singleton<GameWorld>.Instance?.TryCast<NarrateGameWorld>() == null)
        {
            return;
        }

        try
        {
            PropChanges.Apply(ChangedScenesFeature.Log);
            RaidSeason.ChangePlants();
        }
        catch (Exception e)
        {
            ChangedScenesFeature.Log.LogError(e);
        }
    }
}
