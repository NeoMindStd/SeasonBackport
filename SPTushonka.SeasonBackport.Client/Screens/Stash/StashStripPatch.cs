using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Stash;

public class MenuUIStashStripPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MenuUI), nameof(MenuUI.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        StashCategoryStrips.Fit();
    }
}

public class CommonUIStashStripPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CommonUI), nameof(CommonUI.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        StashCategoryStrips.Fit();
    }
}
