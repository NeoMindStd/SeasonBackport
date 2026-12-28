using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ItemViews.Patches;

public class OwnPlaceHighlightPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GridView), nameof(GridView.HighlightItemViewPosition));
    }

    [PatchPrefix]
    public static bool PatchPrefix(GridView __instance, DragItemContext itemContext, ItemContext targetItemContext, bool preview)
    {
        if (preview || itemContext == null || MultiSelectDrag.IsActive || !OwnPlace.IsHovered(__instance, itemContext, targetItemContext))
        {
            return true;
        }

        CloseTooltip(__instance);
        if (targetItemContext != null)
        {
            targetItemContext.InventoryError = new ItemManipulator.ItemAlreadyThereError(itemContext.Item);
        }

        __instance.HideHighlightPanel();
        return false;
    }

    // The game leaves the reason of the last cell open over a cell that takes the item
    [PatchPostfix]
    public static void PatchPostfix(GridView __instance, DragItemContext itemContext, ItemContext targetItemContext, bool preview)
    {
        if (preview || itemContext == null || MultiSelectDrag.IsActive || !IsTooltipOpen(__instance))
        {
            return;
        }

        if (!__instance.CanAccept(itemContext, targetItemContext, out var operation) || operation.Error != null)
        {
            return;
        }

        var destroyed = operation.Value?.TryCast<IPossibleDestroyResult>();
        if (destroyed == null || !destroyed.ItemsDestroyRequired)
        {
            CloseTooltip(__instance);
        }
    }

    private static bool IsTooltipOpen(GridView view)
    {
        var uiContext = view._itemUiContext;
        return uiContext != null && uiContext.Tooltip != null && uiContext.Tooltip.isActiveAndEnabled;
    }

    private static void CloseTooltip(GridView view)
    {
        if (IsTooltipOpen(view))
        {
            view._itemUiContext.Tooltip.Close();
        }
    }
}

// The game would move the item to another cell of the container it lies in
public class OwnContainerDropPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GridView), nameof(GridView.AcceptItem));
    }

    [PatchPrefix]
    public static bool PatchPrefix(
        GridView __instance,
        DragItemContext itemContext,
        ItemContext targetItemContext,
        ref Il2CppSystem.Threading.Tasks.Task __result
    )
    {
        if (!OwnPlace.IsContainerHovered(__instance, itemContext, targetItemContext))
        {
            return true;
        }

        itemContext.DragCancelled();
        ItemUiContext.PlayOperationSound(itemContext.Item, null);
        __result = Il2CppSystem.Threading.Tasks.Task.CompletedTask;
        return false;
    }
}
