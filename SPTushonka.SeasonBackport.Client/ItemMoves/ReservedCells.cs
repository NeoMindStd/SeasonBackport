using System;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;

namespace SPTushonka.SeasonBackport.ItemMoves;

/// <summary>
///     Grid cells that a running operation is going to fill
/// </summary>
public static class ReservedCells
{
    private static Reservation[] _reservations = [];

    [ThreadStatic]
    private static int _checks;

    public static bool IsEmpty
    {
        get { return _reservations.Length == 0; }
    }

    // An operation that already runs has to finish, so the cells are only closed to checks
    internal static bool IsChecking
    {
        get { return _reservations.Length > 0 && _checks > 0; }
    }

    internal static void BeginCheck()
    {
        _checks++;
    }

    internal static void EndCheck()
    {
        _checks--;
    }

    internal static void Reserve(AbstractOperation operation)
    {
        var oneItem = operation.TryCast<IOneItemOperation>();
        if (oneItem != null)
        {
            Reserve(operation, oneItem.Item1, oneItem.To1);
        }

        var twoItems = operation.TryCast<ITwoItemOperation>();
        if (twoItems != null)
        {
            Reserve(operation, twoItems.Item2, twoItems.To2);
        }
    }

    internal static void Release(AbstractOperation operation)
    {
        var released = Array.FindAll(_reservations, reservation => reservation.Operation.Pointer == operation.Pointer);
        if (released.Length == 0)
        {
            return;
        }

        _reservations = Array.FindAll(_reservations, reservation => reservation.Operation.Pointer != operation.Pointer);
        foreach (var reservation in released)
        {
            reservation.Grid.FillSpaceBuffer();
        }
    }

    internal static void Clear()
    {
        _reservations = [];
    }

    /// <summary>
    ///     Whether a running operation is going to fill one of the cells
    /// </summary>
    /// <param name="grid">Grid to look at</param>
    /// <param name="location">Upper left cell of the item</param>
    /// <param name="size">Size of the item as it lies in the grid</param>
    /// <returns>True when a cell is reserved</returns>
    public static bool Contains(Grid grid, LocationInGrid location, IntVec2 size)
    {
        var cells = new CellRange(location, size);
        foreach (var reservation in _reservations)
        {
            if (reservation.Grid.Pointer == grid.Pointer && reservation.Cells.Overlaps(cells))
            {
                return true;
            }
        }

        return false;
    }

    internal static void MarkTaken(Grid grid)
    {
        foreach (var reservation in _reservations)
        {
            if (reservation.Grid.Pointer == grid.Pointer)
            {
                MarkTaken(grid, reservation.Cells);
            }
        }
    }

    private static void Reserve(AbstractOperation operation, Item item, ItemAddress address)
    {
        var place = address?.TryCast<GridItemAddress>();
        if (item == null || place == null)
        {
            return;
        }

        var grid = place.Grid;
        var cells = new CellRange(place.LocationInGrid, item.CalculateRotatedSize(place.LocationInGrid.r));
        _reservations = [.. _reservations, new Reservation(operation, grid, cells)];
        grid.FillSpaceBuffer();
    }

    private static void MarkTaken(Grid grid, CellRange cells)
    {
        var width = grid.GridWidth;
        var right = Math.Min(cells.Right, width);
        var bottom = Math.Min(cells.Bottom, grid.GridHeight);
        for (var y = cells.Top; y < bottom; y++)
        {
            MarkTaken(grid.Horizontal, y * width, 1, cells.Left, right);
        }

        for (var x = cells.Left; x < right; x++)
        {
            MarkTaken(grid.Vertical, x, width, cells.Top, bottom);
        }
    }

    // Each entry counts the free cells up to the next item, -1 stands for a grid that grows
    private static void MarkTaken(Il2CppSystem.Collections.Generic.List<int> freeCells, int offset, int step, int start, int end)
    {
        for (var i = end - 1; i >= start; i--)
        {
            freeCells[offset + (i * step)] = 0;
        }

        for (var i = start - 1; i >= 0; i--)
        {
            var free = freeCells[offset + (i * step)];
            if (free != -1 && free <= start - i)
            {
                return;
            }

            freeCells[offset + (i * step)] = start - i;
        }
    }

    private sealed record Reservation(AbstractOperation Operation, Grid Grid, CellRange Cells);

    private sealed record CellRange(int Left, int Top, int Right, int Bottom)
    {
        public CellRange(LocationInGrid location, IntVec2 size)
            : this(location.x, location.y, location.x + size.X, location.y + size.Y) { }

        public bool Overlaps(CellRange other)
        {
            return Left < other.Right && other.Left < Right && Top < other.Bottom && other.Top < Bottom;
        }
    }
}
