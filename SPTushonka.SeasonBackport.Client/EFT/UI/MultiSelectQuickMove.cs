using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using SPTushonka.SeasonBackport.MultiSelect;

namespace EFT.UI;

public static class MultiSelectQuickMove
{
    public static bool TryHandleHotkey(ItemUiContext uiContext, ItemContext clicked)
    {
        if (!MultiSelectSelection.IsPack(clicked.Item))
        {
            return false;
        }

        if (!MoveRunner.IsRunning)
        {
            MoveRunner.Move(uiContext._itemController, PlanMove(uiContext, clicked), null);
        }

        return true;
    }

    public static bool TryHandleEquip(ItemUiContext uiContext, ItemContext clicked)
    {
        if (!IsEquipPack(uiContext, clicked))
        {
            return false;
        }

        if (!MoveRunner.IsRunning)
        {
            var fallback = new StringError(MultiSelectTexts.NoFreeSlot);
            MoveRunner.Equip(uiContext._itemController, PlanEquip(uiContext, clicked), fallback);
        }

        return true;
    }

    public static bool IsEquipPack(ItemUiContext uiContext, ItemContext clicked)
    {
        return MultiSelectSelection.IsPack(clicked.Item)
            && QuickEquip.GetEquipment(uiContext) != null
            && uiContext.GetItemContextInteractions(clicked).IsActive(EItemInfoButton.Equip);
    }

    public static QuickPlan PlanMove(ItemUiContext uiContext, ItemContext clicked)
    {
        QuickPlan plan = new();
        if (!QuickMove.TryGetTarget(uiContext, clicked, uiContext._itemController, out var target, out var error))
        {
            plan.SetError(error);
            return plan;
        }

        using MultiSelectSimulation simulation = new(uiContext._itemController);
        foreach (var entry in MultiSelectSelection.GetMovable(clicked.Item))
        {
            if (!entry.Item.IsSame(target) && !entry.Item.IsChildOf(target))
            {
                TakeWhole(simulation, uiContext._itemController, entry, target, plan);
            }
        }

        return plan;
    }

    public static QuickPlan PlanEquip(ItemUiContext uiContext, ItemContext clicked)
    {
        QuickPlan plan = new();
        var equipment = QuickEquip.GetEquipment(uiContext);
        using MultiSelectSimulation simulation = new(uiContext._itemController);
        foreach (var entry in MultiSelectSelection.GetMovable(clicked.Item))
        {
            var context = entry.CreateContext();
            var available = QuickEquip.GetAvailability(uiContext, context);
            context.Dispose();
            if (available.Failed)
            {
                if (!string.IsNullOrEmpty(available.Error))
                {
                    plan.SetError(new StringError(available.Error));
                }

                continue;
            }

            if (!QuickEquip.TryFindSlot(equipment, entry.Item, out var address, out var error))
            {
                plan.SetError(error);
                continue;
            }

            var move = ItemManipulator.Move(entry.Item, address, uiContext._itemController, true);
            if (move.Failed)
            {
                plan.SetError(move.Error);
            }
            else if (simulation.TryApply(entry.Item, move.Value, out var reason))
            {
                plan.Add(entry, move.Value);
            }
            else
            {
                plan.SetError(reason);
            }
        }

        return plan;
    }

    // A stack can fill up several other stacks, with one move for each
    private static void TakeWhole(
        MultiSelectSimulation simulation,
        ItemController controller,
        SelectedItem entry,
        CompoundItem target,
        QuickPlan plan
    )
    {
        var item = entry.Item;
        while (true)
        {
            var count = item.StackObjectsCount;
            var operation = QuickMove.FindPlace(item, controller, target);
            if (operation.Failed)
            {
                plan.SetError(QuickMove.Explain(operation.Error, target));
                return;
            }

            if (!simulation.TryApply(item, operation.Value, out var reason))
            {
                plan.SetError(reason);
                return;
            }

            plan.Add(entry, operation.Value);
            if (operation.Value is not TransferResult || item.StackObjectsCount <= 0 || item.StackObjectsCount >= count)
            {
                return;
            }
        }
    }
}
