using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Seasons;

public class SeasonObjectsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LevelSettings), nameof(LevelSettings.OnPostLoadingScene));
    }

    // The map loading prepares decals, culling and sound after this
    [PatchPrefix]
    public static void PatchPrefix()
    {
        SeasonsFeature.Place();
    }
}
