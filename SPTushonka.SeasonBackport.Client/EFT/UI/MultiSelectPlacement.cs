using System.Collections.Generic;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.SeasonBackport.MultiSelect;
using UnityEngine;
using Grid = EFT.InventoryLogic.Grid;

namespace EFT.UI;

public sealed class MultiSelectPlacement
{
    private readonly DragItemContext _leader;
    private readonly List<SelectedItem> _entries;
    private int _alreadyThere;

    private MultiSelectPlacement(DropTarget target, DragItemContext leader)
    {
        Target = target;
        _leader = leader;
        _entries = MultiSelectSelection.GetMovable(leader.Item);
    }

    public DropTarget Target { get; }

    public List<SelectionMove> Moves { get; } = [];

    /// <summary>
    ///     Cells the group covers at the cursor, empty when the items have no fixed distance to each other
    /// </summary>
    public List<FormationPlace> Formation { get; } = [];

    public bool IsFill { get; private set; }

    public Error Error { get; private set; }

    public Item ErrorItem { get; private set; }

    public bool Fits => Moves.Count > 0 || (_alreadyThere > 0 && Error == null);

    public bool IsAlreadyThere => Fits && Moves.Count == 0;

    public static MultiSelectPlacement Create(DropTarget target, DragItemContext leader)
    {
        MultiSelectPlacement plan = new(target, leader);
        plan.Build();
        return plan;
    }

    public static bool HasReceiver(DropTarget target, DragItemContext leader)
    {
        if (target.Receiver == null)
        {
            return false;
        }

        MultiSelectPlacement plan = new(target, leader);
        plan.PlaceIntoTarget();
        return plan.Fits;
    }

    private void Build()
    {
        var gridView = Target.GridView;
        if (gridView == null)
        {
            PlaceIntoTarget();
            return;
        }

        var location = gridView.CalculateItemLocation(_leader);
        if (gridView._nonInteractable || gridView.Grid is ReferenceGrid || location == null)
        {
            return;
        }

        if (IsBlocked(gridView.Grid, location))
        {
            return;
        }

        BuildFormation(location);
        if (Target.Receiver != null)
        {
            PlaceIntoTarget();
            return;
        }

        if (gridView.SourceContext.IsDropAvailable(_leader) && TryPlaceFormation(gridView))
        {
            return;
        }

        IsFill = true;
        Fill(GetFillGrids(gridView.Grid));
    }

    private static bool IsBlocked(Grid grid, LocationInGrid location)
    {
        if (location.x < 0 || location.y < 0 || location.x >= grid.GridWidth || location.y >= grid.GridHeight)
        {
            return false;
        }

        var item = grid.GetItemAt(location);
        return item != null && MultiSelectSelection.Find(item) == null && !DropTarget.IsReceiver(item);
    }

    private void BuildFormation(LocationInGrid location)
    {
        if (!MultiSelectDrag.HasFormation)
        {
            return;
        }

        foreach (var entry in _entries)
        {
            var address = entry.GridAddress;
            if (address == null || !MultiSelectDrag.TryGetOffset(entry, out var offset))
            {
                Formation.Clear();
                return;
            }

            var rotation = entry == _entries[0] ? location.r : address.LocationInGrid.r;
            RectInt area = new(new Vector2Int(location.x, location.y) + offset, entry.Item.GetCells(rotation));
            Formation.Add(new FormationPlace(entry, area, rotation));
        }
    }

    private bool TryPlaceFormation(GridView gridView)
    {
        if (Formation.Count == 0)
        {
            return false;
        }

        var grid = gridView.Grid;
        var rotationLock = gridView.SourceContext.RotationLock;
        GridCells cells = new(grid, MultiSelectSelection.Items);
        foreach (var place in Formation)
        {
            if (!cells.IsFree(place.Area) || (rotationLock.HasValue && rotationLock.Value != place.Rotation))
            {
                return false;
            }
        }

        using MultiSelectSimulation simulation = new(Target.Controller);
        List<FormationPlace> waiting = [.. Formation];
        while (waiting.Count > 0)
        {
            var index = waiting.FindIndex(place => !IsOccupied(place, waiting, grid));
            if (index < 0 || !TryPlace(simulation, waiting[index].Entry, grid.CreateItemAddress(waiting[index].Location), out _))
            {
                Moves.Clear();
                _alreadyThere = 0;
                return false;
            }

            waiting.RemoveAt(index);
        }

        return true;
    }

    private static bool IsOccupied(FormationPlace place, List<FormationPlace> waiting, Grid grid)
    {
        foreach (var other in waiting)
        {
            var address = other.Entry.GridAddress;
            if (other == place || !address.Grid.IsSame(grid))
            {
                continue;
            }

            var location = address.LocationInGrid;
            if (place.Area.Overlaps(new RectInt(new Vector2Int(location.x, location.y), other.Entry.Item.GetCells(location.r))))
            {
                return true;
            }
        }

        return false;
    }

    private void PlaceIntoTarget()
    {
        var receiver = Target.Receiver;
        if (receiver != null && receiver.HasGrids())
        {
            IsFill = true;
            Fill(SortByArea(((CompoundItem)receiver).Grids));
            return;
        }

        using MultiSelectSimulation simulation = new(Target.Controller);
        foreach (var entry in _entries)
        {
            var context = entry.CreateDragContext(_leader);
            Error error;
            if (!Target.CanAccept(context, out var operation))
            {
                error = operation?.Error;
            }
            else if (simulation.TryApply(entry.Item, operation.Value, out error))
            {
                Moves.Add(new SelectionMove(entry, null));
            }

            SetError(error, entry.Item);
            context.Dispose();
        }
    }

    private void Fill(List<Grid> grids)
    {
        using MultiSelectSimulation simulation = new(Target.Controller);
        foreach (var entry in GetFillOrder())
        {
            Error reason = null;
            var placed = false;
            foreach (var grid in grids)
            {
                var fits = grid.CheckCompatibility(entry.Item);
                var address = fits ? grid.FindLocationForItem(entry.Item) : null;
                Error error;
                if (!fits)
                {
                    error = new Grid.ItemFiltersWontAllowError(entry.Item, grid);
                }
                else if (address == null)
                {
                    error = new Grid.NoFreeSpaceError(entry.Item, grid);
                }
                else if (TryPlace(simulation, entry, address, out error))
                {
                    placed = true;
                    break;
                }

                if (IsBetterReason(error, reason))
                {
                    reason = error;
                }
            }

            if (!placed)
            {
                SetError(reason ?? new NoFreeSpaceError(entry.Item), entry.Item);
            }
        }
    }

    private bool TryPlace(MultiSelectSimulation simulation, SelectedItem entry, ItemAddress address, out Error error)
    {
        error = null;
        if (address.Equals(entry.Item.CurrentAddress))
        {
            _alreadyThere++;
            return true;
        }

        var move = ItemManipulator.Move(entry.Item, address, Target.Controller, true);
        if (move.Failed)
        {
            error = move.Error;
            if (error is not ItemManipulator.ItemAlreadyThereError)
            {
                return false;
            }

            error = null;
            _alreadyThere++;
            return true;
        }

        if (!simulation.TryApply(entry.Item, move.Value, out error))
        {
            return false;
        }

        Moves.Add(new SelectionMove(entry, move.Value));
        return true;
    }

    private void SetError(Error error, Item item)
    {
        if (Error == null && error != null && error is not ItemManipulator.ItemAlreadyThereError)
        {
            Error = error;
            ErrorItem = item;
        }
    }

    // A missing place says less than any other reason
    private static bool IsBetterReason(Error error, Error current)
    {
        return error != null && (current == null || (IsNoSpace(current) && !IsNoSpace(error)));
    }

    private static bool IsNoSpace(Error error)
    {
        return error is NoFreeSpaceError or Grid.NoFreeSpaceError;
    }

    private static List<Grid> GetFillGrids(Grid hovered)
    {
        var grids = SortByArea(hovered.ParentItem.Grids);
        grids.RemoveAll(grid => grid.IsSame(hovered));
        grids.Insert(0, hovered);
        return grids;
    }

    private static List<Grid> SortByArea(Il2CppReferenceArray<Grid> grids)
    {
        List<Grid> sorted = [];
        foreach (var grid in grids)
        {
            var area = grid.GridWidth * grid.GridHeight;
            var index = sorted.FindIndex(other => other.GridWidth * other.GridHeight > area);
            sorted.Insert(index < 0 ? sorted.Count : index, grid);
        }

        return sorted;
    }

    private List<SelectedItem> GetFillOrder()
    {
        List<SelectedItem> ordered = [.. _entries];
        ordered.Sort(
            (a, b) =>
            {
                var result = CompareSize(a, b);
                if (result == 0)
                {
                    result = ComparePosition(a, b);
                }

                return result == 0 ? _entries.IndexOf(a).CompareTo(_entries.IndexOf(b)) : result;
            }
        );
        return ordered;
    }

    private static int CompareSize(SelectedItem a, SelectedItem b)
    {
        var first = a.Item.GetCells(ItemRotation.Horizontal);
        var second = b.Item.GetCells(ItemRotation.Horizontal);
        var result = (second.x * second.y).CompareTo(first.x * first.y);
        return result == 0 ? Mathf.Max(second.x, second.y).CompareTo(Mathf.Max(first.x, first.y)) : result;
    }

    private static int ComparePosition(SelectedItem a, SelectedItem b)
    {
        var first = a.GridAddress?.LocationInGrid;
        var second = b.GridAddress?.LocationInGrid;
        if (first == null || second == null)
        {
            return (first == null).CompareTo(second == null);
        }

        var result = first.y.CompareTo(second.y);
        return result == 0 ? first.x.CompareTo(second.x) : result;
    }
}
