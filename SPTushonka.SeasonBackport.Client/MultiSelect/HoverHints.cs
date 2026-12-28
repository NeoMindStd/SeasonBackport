using System;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using EFT.UI.Insurance;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class HoverHints
{
    private static GridItemView _view;

    public static void Update()
    {
        if (_view == null || _view.Item == null)
        {
            return;
        }

        if (InventoryModifiers.CtrlDownOrUp || InventoryModifiers.AltDownOrUp)
        {
            _view.ShowTooltip();
        }
    }

    public static void OnTooltipShown(GridItemView view)
    {
        _view = view;
        var isMove = InventoryModifiers.Ctrl;
        if ((!isMove && !InventoryModifiers.Alt) || !HasHint(view))
        {
            return;
        }

        try
        {
            var hint = isMove ? GetMoveHint(view.ItemUiContext, view) : GetEquipHint(view.ItemUiContext, view.ItemContext);
            if (!string.IsNullOrEmpty(hint))
            {
                var tooltip = view.ItemUiContext.Tooltip;
                tooltip.Show($"{tooltip._label.text}\n\n{hint}");
            }
        }
        catch (Exception exception)
        {
            MultiSelectFeature.Log.LogError(exception);
        }
    }

    public static void OnTooltipHidden(GridItemView view)
    {
        if (view.IsSame(_view))
        {
            _view = null;
        }
    }

    private static bool HasHint(GridItemView view)
    {
        if (view is InsuranceItemView or RagfairNewOfferItemView or StaticGridItemView or TradingItemView or TransferItemView)
        {
            return false;
        }

        if (view.Item == null || view.ItemContext == null || view.ItemController == null || view.ItemUiContext._dragItemContext != null)
        {
            return false;
        }

        // The tooltip can show an error or a repair text instead of the name
        var name = view.GetItemName();
        return !string.IsNullOrEmpty(name) && view.ItemUiContext.Tooltip._label.text.StartsWith(name, StringComparison.Ordinal);
    }

    private static string GetMoveHint(ItemUiContext uiContext, GridItemView view)
    {
        var context = view.ItemContext;
        if (MultiSelectSelection.IsPack(context.Item))
        {
            var plan = MultiSelectQuickMove.PlanMove(uiContext, context);
            return Format(plan, MultiSelectTexts.QuickMoveCountTo, MultiSelectTexts.QuickMoveFail);
        }

        var operation = QuickMove.Resolve(uiContext, context, view.ItemController, out var error);
        return operation == null
            ? FormatError(error, MultiSelectTexts.QuickMoveFail)
            : FormatPlace(MultiSelectTexts.QuickMoveTo, PlaceNames.Get(operation));
    }

    private static string GetEquipHint(ItemUiContext uiContext, ItemContext context)
    {
        var equipment = QuickEquip.GetEquipment(uiContext);
        if (equipment == null)
        {
            return null;
        }

        if (MultiSelectQuickMove.IsEquipPack(uiContext, context))
        {
            var plan = MultiSelectQuickMove.PlanEquip(uiContext, context);
            return Format(plan, MultiSelectTexts.QuickEquipCountTo, MultiSelectTexts.NoFreeSlot);
        }

        var available = QuickEquip.GetAvailability(uiContext, context);
        if (available.Failed)
        {
            return string.IsNullOrEmpty(available.Error) ? null : FormatError(new StringError(available.Error), null);
        }

        if (!QuickEquip.TryFindSlot(equipment, context.Item, out var address, out var error))
        {
            return FormatError(error, MultiSelectTexts.NoFreeSlot);
        }

        var move = ItemManipulator.Move(context.Item, address, uiContext._itemController, true);
        return move.Failed
            ? FormatError(move.Error, MultiSelectTexts.NoFreeSlot)
            : FormatPlace(MultiSelectTexts.QuickEquipTo, PlaceNames.Get(address));
    }

    private static string Format(QuickPlan plan, string key, string failKey)
    {
        if (plan.ItemCount == 0)
        {
            return FormatError(plan.Error, failKey);
        }

        var error = plan.Error == null ? null : FormatError(plan.Error, failKey);
        if (plan.Destinations.Count == 0)
        {
            return error;
        }

        var place = MultiSelectTexts.Highlight(string.Join(", ", plan.Destinations));
        var text = MultiSelectTexts.Format(key, MultiSelectTexts.Highlight(plan.ItemCount), place);
        return error == null ? text : $"{text}\n{error}";
    }

    private static string FormatPlace(string key, string place)
    {
        return string.IsNullOrEmpty(place) ? null : MultiSelectTexts.Format(key, MultiSelectTexts.Highlight(place));
    }

    private static string FormatError(Error error, string failKey)
    {
        var text = MultiSelectErrors.Describe(error);
        return $"<color=red>{(string.IsNullOrEmpty(text) ? MultiSelectTexts.Get(failKey) : text)}</color>";
    }
}
