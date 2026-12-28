using System.Reflection;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine.EventSystems;

namespace SPTushonka.SeasonBackport.MultiSelect.Patches;

public class BeginDragPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.OnBeginDrag));
    }

    [PatchPostfix]
    public static void PatchPostfix(ItemView __instance)
    {
        MultiSelectDrag.Begin(__instance);
    }
}

public class DragPanelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DraggedItemView), nameof(DraggedItemView.Construct));
    }

    [PatchPostfix]
    public static void PatchPostfix(DraggedItemView __instance)
    {
        DragPanel.Show(__instance);
    }
}

public class EndDragPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.OnEndDrag));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        MultiSelectDrag.Update();
    }
}

public class EscapeDragPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(InputPreset), nameof(InputPreset.UpdateInput));
    }

    [PatchPostfix]
    public static void PatchPostfix(Il2CppSystem.Collections.Generic.List<ECommand> commands)
    {
        var uiContext = ItemUiContext.Instance;
        if (uiContext == null || uiContext._dragItemContext == null || !commands.Remove(ECommand.Escape))
        {
            return;
        }

        uiContext._dragItemContext.DragCancelled();
    }
}

public class CancelDragPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.DragStateHandler));
    }

    [PatchPostfix]
    public static void PatchPostfix(ItemView __instance, bool isBeingDragged)
    {
        var draggedView = __instance.DraggedItemView;
        if (isBeingDragged || draggedView == null)
        {
            return;
        }

        __instance.DraggedItemView = null;
        __instance._lastKnownMouseEvent = null;
        draggedView.Kill();
        MultiSelectDrag.Finish();
    }
}

public class DropPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.ProcessItem));
    }

    [PatchPrefix]
    public static bool PatchPrefix(DragItemContext dragItemContext, PointerEventData eventData)
    {
        return !MultiSelectDrag.TryDrop(dragItemContext, eventData);
    }
}

// The game only splits a stack while Ctrl is held, which has to do nothing for a group
public class DropOnItemPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(ItemController),
            nameof(ItemController.ExecutePossibleAction),
            [typeof(ItemContext), typeof(Item), typeof(bool), typeof(bool)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(ref bool partialTransferOnly)
    {
        partialTransferOnly &= !MultiSelectDrag.IsActive && !MoveRunner.IsDropping;
    }
}

public class DropAtPlacePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(ItemController),
            nameof(ItemController.ExecutePossibleAction),
            [typeof(ItemContext), typeof(ItemAddress), typeof(bool), typeof(bool)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(ref bool partialTransferOnly)
    {
        partialTransferOnly &= !MultiSelectDrag.IsActive && !MoveRunner.IsDropping;
    }
}

public class DropSoundPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.PlayOperationSound));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return !MoveRunner.IsDropping;
    }
}

public class RotateItemPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DraggedItemView), nameof(DraggedItemView.RotateItem));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return !MultiSelectDrag.IsActive;
    }
}

public class RotateByInputPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DraggedItemView), nameof(DraggedItemView.RotateByInput));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return !MultiSelectDrag.IsActive;
    }
}

public class GridHighlightPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GridView), nameof(GridView.HighlightItemViewPosition));
    }

    [PatchPrefix]
    public static bool PatchPrefix(GridView __instance, DragItemContext itemContext, ItemContext targetItemContext, bool preview)
    {
        if (preview || !MultiSelectDrag.IsActive)
        {
            return true;
        }

        PlacementHighlight.Show(__instance, itemContext, targetItemContext);
        return false;
    }
}

public class HideGridHighlightPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GridView), nameof(GridView.DisableHighlight));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        PlacementHighlight.Hide();
    }
}

public class SlotHighlightPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SlotView), nameof(SlotView.HighlightItemViewPosition));
    }

    [PatchPrefix]
    public static bool PatchPrefix(SlotView __instance, DragItemContext itemContext, ItemContext targetItemContext, bool preview)
    {
        if (preview || !MultiSelectDrag.IsActive || __instance.Slot == null)
        {
            return true;
        }

        PlacementHighlight.Show(__instance, itemContext, targetItemContext);
        return false;
    }
}

// The highlight of the group stretches the grid itself
public class FitGridPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(AutoResizableGridView), nameof(AutoResizableGridView.FitGridForItem));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return !MultiSelectDrag.IsActive;
    }
}

public class ItemAcceptPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GridItemView), nameof(GridItemView.CheckAcceptHandler));
    }

    [PatchPrefix]
    public static bool PatchPrefix(GridItemView __instance, DragItemContext dragItemContext)
    {
        if (dragItemContext == null || !MultiSelectSelection.CanLead(dragItemContext.Item))
        {
            return true;
        }

        ReceiverHighlight.Add(__instance, dragItemContext);
        return false;
    }
}

public class SlotAcceptPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SlotView), nameof(SlotView.CheckAcceptHandler));
    }

    [PatchPrefix]
    public static bool PatchPrefix(DragItemContext dragItemContext)
    {
        return dragItemContext == null || !MultiSelectSelection.CanLead(dragItemContext.Item);
    }
}
