using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Stash;

public class HandbookFilterTabGroupPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(HandbookFilterPanel), nameof(HandbookFilterPanel.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(HandbookFilterPanel __instance)
    {
        FilterTabGroupPatch.UseFilterTabGroup(__instance);
    }
}

public class FilterTabGroupPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(FilterPanel), nameof(FilterPanel.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(FilterPanel __instance)
    {
        UseFilterTabGroup(__instance);
    }

    internal static void UseFilterTabGroup(FilterPanel panel)
    {
        var group = panel._tabs;
        if (group == null || group.TryCast<FilterTabGroup>() != null)
        {
            return;
        }

        group.Close();
        panel._tabs = new FilterTabGroup(group._tabs, group._initialTab, false);
    }
}

public class SelectedTabClickPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(TabGroup), nameof(TabGroup.SelectionChangedHandler));
    }

    [PatchPrefix]
    public static void PatchPrefix(TabGroup __instance, Tab tab, bool isSelected)
    {
        if (!isSelected && !__instance._isChangingSelection)
        {
            __instance.TryCast<FilterTabGroup>()?.SelectedTabClickHandler(tab);
        }
    }
}

public class FilterTabClickPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Tab), nameof(Tab.OnPointerClick));
    }

    [PatchPrefix]
    public static bool PatchPrefix(Tab __instance)
    {
        if (!__instance._selected || !__instance.Interactable || __instance.TryCast<FilterTab>() == null)
        {
            return true;
        }

        __instance.HandlePointerClick(true);
        return false;
    }
}
