using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class CloseTooltipsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.CloseTooltips));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        SeasonTooltip.Close();
    }
}

public class CloseAllWindowsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.CloseAllWindows));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        SeasonTooltip.Close();
    }
}
