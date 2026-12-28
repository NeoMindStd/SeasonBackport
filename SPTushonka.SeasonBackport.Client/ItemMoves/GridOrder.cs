using System.Collections.Generic;
using EFT.InventoryLogic;

namespace SPTushonka.SeasonBackport.ItemMoves;

internal static class GridOrder
{
    /// <summary>
    ///     Sort the grids of each item by their size, the containers of different items keep their order
    /// </summary>
    /// <param name="containers">Containers to search for a free place</param>
    /// <returns>Containers with the smallest grid of an item first</returns>
    public static List<IContainer> SmallFirst(Il2CppSystem.Collections.Generic.IEnumerable<IContainer> containers)
    {
        List<IContainer> ordered = [];
        if (containers == null)
        {
            return ordered;
        }

        var source = new Il2CppSystem.Collections.Generic.List<IContainer>(containers);
        Item parent = null;
        var start = 0;
        for (var i = 0; i < source.Count; i++)
        {
            var container = source[i];
            if (container == null)
            {
                continue;
            }

            var grid = container.TryCast<Grid>();
            if (grid == null)
            {
                ordered.Add(container);
                parent = null;
                continue;
            }

            if (parent == null || parent.Pointer != grid.ParentItem.Pointer)
            {
                parent = grid.ParentItem;
                start = ordered.Count;
            }

            var index = ordered.Count;
            var size = GetSize(grid);
            while (index > start && GetSize(ordered[index - 1].Cast<Grid>()) > size)
            {
                index--;
            }

            ordered.Insert(index, container);
        }

        return ordered;
    }

    private static int GetSize(Grid grid)
    {
        return grid.GridWidth * grid.GridHeight;
    }
}
