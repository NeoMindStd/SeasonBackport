using System.Reflection;
using EFT;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.PassPages;

public class SeasonIntroPatch : ModulePatch
{
    private const string PrefsKey = "UITutorial/Leagues";

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SeasonsLeaguesTab), nameof(SeasonsLeaguesTab.Show));
    }

    [PatchPrefix]
    public static void PatchPrefix(SeasonsHubScreen.SeasonsHubScreenController __0, out string __state)
    {
        var season = __0.GetSeasonalRewards();
        __state = season == null ? null : $"{PrefsKey}/{season.Id}";
        PrefsUtils.SetBool(PrefsKey, __state == null || PrefsUtils.GetBoolForProfile(__state));
    }

    [PatchPostfix]
    public static void PatchPostfix(string __state)
    {
        if (__state != null && PrefsUtils.GetBool(PrefsKey))
        {
            PrefsUtils.SetBoolForProfile(__state, true);
        }
    }
}
