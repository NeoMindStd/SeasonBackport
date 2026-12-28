using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ChangedAssets.Patches;

public class MenuTrackPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MenuEnvironmentAudioController), nameof(MenuEnvironmentAudioController.Initialize));
    }

    [PatchPrefix]
    public static void PatchPrefix(MenuEnvironmentAudioCatalog catalog)
    {
        SceneSounds.ChangeMenuTrack(catalog);
    }
}
