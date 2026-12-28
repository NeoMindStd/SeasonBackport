using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Reflection.Il2Cpp;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class QuickMove
{
    private const ItemManipulator.EMoveItemOrder MoveOrder =
        ItemManipulator.EMoveItemOrder.MoveToAnotherSide | ItemManipulator.EMoveItemOrder.IgnoreItemParent;

    /// <summary>
    ///     Find the step that a Ctrl click on an item would run
    /// </summary>
    /// <param name="uiContext">Inventory the item is shown in</param>
    /// <param name="context">Clicked item</param>
    /// <param name="controller">Owner that runs the step</param>
    /// <param name="error">Reason when there is no step</param>
    /// <returns>Step to run, or null when the item has to stay</returns>
    public static IOperationResult Resolve(ItemUiContext uiContext, ItemContext context, ItemController controller, out Error error)
    {
        if (!TryGetTarget(uiContext, context, controller, out var target, out error))
        {
            return null;
        }

        var operation = FindOperation(context.Item, controller, target, out error);
        if (operation == null)
        {
            error ??= new StringError(MultiSelectTexts.QuickMoveFail);
        }

        return operation;
    }

    /// <summary>
    ///     Move an item to the other side of the screen. Only a missing place and the discard limit show a warning
    /// </summary>
    /// <param name="uiContext">Inventory the item is shown in</param>
    /// <param name="context">Clicked item</param>
    /// <param name="controller">Owner that runs the step</param>
    public static void Run(ItemUiContext uiContext, ItemContext context, ItemController controller)
    {
        if (!TryGetTarget(uiContext, context, controller, out var target, out _))
        {
            return;
        }

        var operation = FindOperation(context.Item, controller, target, out var error);
        if (operation == null)
        {
            MultiSelectErrors.Show(error);
            return;
        }

        var sound = context.Item.ItemSound;
        controller.RunNetworkTransaction(operation);
        uiContext.Tooltip.Close();
        if (GUISounds.Exist(out var sounds))
        {
            sounds.PlayItemSound(sound, EInventorySoundType.pickup);
        }
    }

    private static IOperationResult FindOperation(Item item, ItemController controller, CompoundItem target, out Error error)
    {
        error = null;
        var result = FindPlace(item, controller, target);
        if (result.Failed)
        {
            error = Explain(result.Error, target);
            return null;
        }

        var operation = result.Value;
        if (operation == null || !controller.CanExecute(operation))
        {
            return null;
        }

        if (operation is IPossibleDestroyResult destroy && destroy.ItemsDestroyRequired)
        {
            error = new DiscardLimitsReachedError(item, destroy.ItemsToDestroy);
            return null;
        }

        return operation;
    }

    public static bool TryGetTarget(
        ItemUiContext uiContext,
        ItemContext context,
        ItemController controller,
        out CompoundItem target,
        out Error error
    )
    {
        target = null;
        var item = context.Item;
        if (IsRunningRecorder(uiContext, item))
        {
            error = new StringError(MultiSelectTexts.QuickMoveFail);
            return false;
        }

        if (!ItemManipulator.CanModifyItem(item, item.Parent, controller, out error))
        {
            return false;
        }

        target = FindTarget(uiContext, context);
        if (target == null)
        {
            error = new StringError(MultiSelectTexts.QuickMoveFail);
        }

        return target != null;
    }

    public static OperationResult FindPlace(Item item, ItemController controller, CompoundItem target)
    {
        return ItemManipulator.QuickFindAppropriatePlace(item, controller, target.AsIl2CppEnumerable<CompoundItem>(), MoveOrder, true);
    }

    public static Error Explain(Error error, CompoundItem target)
    {
        return error switch
        {
            UnknownAddressError => new StringError(MultiSelectTexts.SearchDestination),
            NoFreeSpaceError when target is InventoryEquipment => new StringError(MultiSelectTexts.NoSpace),
            NoFreeSpaceError => new StringError(MultiSelectTexts.Format(MultiSelectTexts.NoSpaceIn, GetName(target))),
            _ => error,
        };
    }

    private static bool IsRunningRecorder(ItemUiContext uiContext, Item item)
    {
        var recorder = uiContext._inventoryController?.RecorderController;
        return recorder != null && (item.IsSame(recorder._activeRecorder) || item.IsSame(recorder._animatingRecorder));
    }

    private static CompoundItem FindTarget(ItemUiContext uiContext, ItemContext context)
    {
        var item = context.Item;
        var equipment = uiContext._leftPanelItem ?? uiContext._inventoryController.Inventory.Equipment;
        var window = uiContext._currentPriorityCompoundItem;
        if (window != null && !item.IsChildOf(window))
        {
            var side = window.IsChildOf(equipment) ? ETargetContainer.Equipment : ETargetContainer.Stash;
            return context.CanQuickMoveTo(side) ? window : null;
        }

        var panel = uiContext._rightPanelItem;
        if (context.CanQuickMoveTo(ETargetContainer.Stash) && panel != null && panel.Length > 0 && !IsInside(item, panel))
        {
            return panel[0];
        }

        return context.CanQuickMoveTo(ETargetContainer.Equipment) ? equipment : null;
    }

    private static bool IsInside(Item item, Il2CppReferenceArray<CompoundItem> containers)
    {
        foreach (var container in containers)
        {
            if (item.IsChildOf(container))
            {
                return true;
            }
        }

        return false;
    }

    private static string GetName(CompoundItem target)
    {
        return (target is Stash ? "Stash" : target.Name).Localized();
    }
}
