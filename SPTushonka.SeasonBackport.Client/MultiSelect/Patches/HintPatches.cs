using System.Reflection;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MultiSelect.Patches;

public class ShowTooltipPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GridItemView), nameof(GridItemView.ShowTooltip));
    }

    [PatchPostfix]
    public static void PatchPostfix(GridItemView __instance)
    {
        HoverHints.OnTooltipShown(__instance);
    }
}

public class HideTooltipPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GridItemView), nameof(GridItemView.HideTooltip));
    }

    [PatchPostfix]
    public static void PatchPostfix(GridItemView __instance)
    {
        HoverHints.OnTooltipHidden(__instance);
    }
}
