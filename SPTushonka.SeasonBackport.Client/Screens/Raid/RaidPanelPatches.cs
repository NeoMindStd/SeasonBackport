using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Raid;

public class RaidPanelLayoutPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CommonUI), nameof(CommonUI.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(CommonUI __instance)
    {
        RaidPanelLayout.Fit(__instance.EftBattleUIScreen);
    }
}

public class AmmoDetailsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(AmmoCountPanel), nameof(AmmoCountPanel.Show));
    }

    [PatchPostfix]
    public static void PatchPostfix(AmmoCountPanel __instance, string __1)
    {
        RaidPanelLayout.ShowDetails(__instance, __1);
    }
}
