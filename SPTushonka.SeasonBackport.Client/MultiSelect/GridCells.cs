using System.Collections.Generic;
using UnityEngine;
using Grid = EFT.InventoryLogic.Grid;

namespace SPTushonka.SeasonBackport.MultiSelect;

/// <summary>
///     Cells of a grid as they are once the selected items have left it
/// </summary>
public sealed class GridCells
{
    private readonly bool[] _taken;
    private readonly int _width;
    private readonly int _height;
    private readonly bool _stretchesDown;
    private readonly bool _stretchesRight;

    public GridCells(Grid grid, IReadOnlyList<SelectedItem> moving)
    {
        _width = grid.GridWidth;
        _height = grid.GridHeight;
        _stretchesDown = grid.CanStretchVertically;
        _stretchesRight = grid.CanStretchHorizontally;
        _taken = new bool[_width * _height];

        var layout = grid.Layout;
        for (var i = 0; i < _taken.Length; i++)
        {
            _taken[i] = layout[i];
        }

        foreach (var entry in moving)
        {
            var address = entry.GridAddress;
            if (address == null || !address.Grid.IsSame(grid))
            {
                continue;
            }

            var location = address.LocationInGrid;
            var size = entry.Item.GetCells(location.r);
            for (var y = location.y; y < Mathf.Min(location.y + size.y, _height); y++)
            {
                for (var x = location.x; x < Mathf.Min(location.x + size.x, _width); x++)
                {
                    _taken[(y * _width) + x] = false;
                }
            }
        }
    }

    public bool IsFree(int x, int y)
    {
        if (x < 0 || y < 0)
        {
            return false;
        }

        if (x >= _width || y >= _height)
        {
            return (x < _width || _stretchesRight) && (y < _height || _stretchesDown);
        }

        return !_taken[(y * _width) + x];
    }

    public bool IsFree(RectInt area)
    {
        for (var y = area.yMin; y < area.yMax; y++)
        {
            for (var x = area.xMin; x < area.xMax; x++)
            {
                if (!IsFree(x, y))
                {
                    return false;
                }
            }
        }

        return true;
    }
}
