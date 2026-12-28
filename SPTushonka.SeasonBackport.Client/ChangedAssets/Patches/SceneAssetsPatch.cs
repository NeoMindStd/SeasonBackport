using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ChangedAssets.Patches;

public class SceneAssetsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LevelSettings), nameof(LevelSettings.OnPostLoadingScene));
    }

    [PatchPrefix]
    public static void PatchPrefix()
    {
        SceneSounds.Change();
        ChainFence.ChangeScenes();
    }
}
