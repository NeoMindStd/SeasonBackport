using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using SPTushonka.SeasonBackport.MultiSelect;

namespace SPTushonka.SeasonBackport.ItemViews;

/// <summary>
///     Drops that would leave an item where it already is
/// </summary>
internal static class OwnPlace
{
    public static bool IsHovered(GridView view, DragItemContext dragged, ItemContext target)
    {
        return CanDrop(view, dragged) && (IsInside(dragged, target) || IsSameCell(view, dragged, target));
    }

    public static bool IsContainerHovered(GridView view, DragItemContext dragged, ItemContext target)
    {
        return CanDrop(view, dragged) && IsInside(dragged, target);
    }

    private static bool CanDrop(GridView view, DragItemContext dragged)
    {
        return view.Grid != null && !view._nonInteractable && view.SourceContext.IsDropAvailable(dragged);
    }

    private static bool IsInside(DragItemContext dragged, ItemContext target)
    {
        if (target == null || !target.Searched || dragged.ItemAddress is not GridItemAddress address)
        {
            return false;
        }

        var container = target.Item;
        if (container is InventoryEquipment || !container.HasGrids())
        {
            return false;
        }

        for (var parent = address.Container.ParentItem; parent != null; parent = parent.GetParentItem())
        {
            if (parent.IsSame(container))
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsSameCell(GridView view, DragItemContext dragged, ItemContext target)
    {
        if (dragged.IgnoreLocation || dragged.ItemAddress is not GridItemAddress address || !address.Grid.IsSame(view.Grid))
        {
            return false;
        }

        if (target != null && !target.ModificationAvailable)
        {
            return false;
        }

        var current = view.Grid.GetItemLocation(dragged.Item);
        var hovered = view.CalculateItemLocation(dragged);
        return current != null && hovered != null && current.x == hovered.x && current.y == hovered.y && current.r == hovered.r;
    }
}
