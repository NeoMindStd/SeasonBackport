using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Stash;

public class GridWindowClosePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GridWindow), nameof(GridWindow.Close));
    }

    [PatchPrefix]
    public static void PatchPrefix(GridWindow __instance, out WindowContext __state)
    {
        __state = SortingTablePriority.FindTableBehind(__instance);
    }

    [PatchPostfix]
    public static void PatchPostfix(WindowContext __state)
    {
        __state?.OnSelectedField?.Invoke();
    }
}

public class SortingTableShowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(SortingTableWindow),
            nameof(SortingTableWindow.Show),
            [typeof(ItemContext), typeof(SortingTable), typeof(BackEndInventoryController), typeof(ItemUiContext)]
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(
        SortingTableWindow __instance,
        ItemContext itemContext,
        ItemUiContext uiContext,
        SortingTableWindow.SortingTableWindowContext __result
    )
    {
        SortingTablePriority.Show(__instance, itemContext, uiContext, __result);
    }
}
