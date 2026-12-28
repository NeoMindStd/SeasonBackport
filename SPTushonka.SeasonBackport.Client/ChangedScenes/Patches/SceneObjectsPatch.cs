using System;
using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ChangedScenes.Patches;

public class SceneObjectsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LevelSettings), nameof(LevelSettings.OnPostLoadingScene));
    }

    [PatchPrefix]
    public static void PatchPrefix()
    {
        SceneMeshes.Change();
        SceneMaterials.Change();
        ServerParts.Turn();
        try
        {
            PropChanges.Apply(ChangedScenesFeature.Log);
            TutorialExit.Change(ChangedScenesFeature.Log);
        }
        catch (Exception e)
        {
            ChangedScenesFeature.Log.LogError(e);
        }
    }

    // The prefix of the seasons finds these walls by their old position
    [PatchPostfix]
    public static void PatchPostfix()
    {
        LabWalls.Widen();
    }
}
