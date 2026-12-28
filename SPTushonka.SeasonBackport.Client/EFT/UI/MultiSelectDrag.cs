using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using SPTushonka.SeasonBackport.MultiSelect;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

/// <summary>
///     Drag of all selected items. The game drags the clicked one and the others follow it as pictures
/// </summary>
public static class MultiSelectDrag
{
    private const float Gap = 8f;
    private const float RowWidth = 252f;

    private static readonly Dictionary<IntPtr, Vector2Int> _offsets = [];
    private static readonly List<ItemContext> _followers = [];
    private static DraggedItemView _draggedView;
    private static RectTransform _ghosts;

    public static bool IsActive => _draggedView != null;

    public static bool HasFormation => _offsets.Count > 0;

    public static bool TryGetOffset(SelectedItem entry, out Vector2Int offset)
    {
        return _offsets.TryGetValue(entry.Item.Pointer, out offset);
    }

    public static void Begin(ItemView view)
    {
        var draggedView = view.DraggedItemView;
        if (IsActive || draggedView == null || !MultiSelectSelection.CanLead(view.Item))
        {
            return;
        }

        var entries = MultiSelectSelection.GetMovable(view.Item);
        _draggedView = draggedView;
        FindOffsets(entries);
        CreateGhosts(entries);
        foreach (var entry in MultiSelectSelection.Items)
        {
            if (entry.View != null && !entry.Item.IsSame(view.Item))
            {
                _followers.Add(entry.View.ItemContext);
                entry.View.ItemContext.DragStarted();
            }
        }

        Update();
    }

    public static void Update()
    {
        if (!IsActive)
        {
            return;
        }

        if (!_draggedView.gameObject.activeSelf)
        {
            Finish();
            return;
        }

        var mouse = Input.mousePosition;
        _ghosts.position = new Vector3(mouse.x, mouse.y, _ghosts.position.z);
    }

    public static bool TryDrop(DragItemContext context, PointerEventData eventData)
    {
        if (!IsActive)
        {
            return false;
        }

        MultiSelectPlacement plan = null;
        try
        {
            var target = DropTarget.Find(eventData.pointerEnter);
            if (target != null)
            {
                plan = MultiSelectPlacement.Create(target, context);
            }
        }
        finally
        {
            context.DragCancelled();
            Finish();
        }

        if (plan == null)
        {
            return true;
        }

        if (plan.Fits)
        {
            MoveRunner.Drop(plan, context);
        }
        else
        {
            MultiSelectErrors.Show(plan.Error);
        }

        return true;
    }

    public static void Finish()
    {
        if (_ghosts != null)
        {
            UnityEngine.Object.Destroy(_ghosts.gameObject);
        }

        foreach (var context in _followers)
        {
            context.DragCancelled();
        }

        _ghosts = null;
        _draggedView = null;
        _followers.Clear();
        _offsets.Clear();
        PlacementHighlight.Hide();
        ReceiverHighlight.Clear();
    }

    private static void FindOffsets(List<SelectedItem> entries)
    {
        foreach (var entry in entries)
        {
            if (!TryFindOffset(entries[0], entry, out var offset))
            {
                _offsets.Clear();
                return;
            }

            _offsets[entry.Item.Pointer] = offset;
        }
    }

    private static bool TryFindOffset(SelectedItem leader, SelectedItem entry, out Vector2Int offset)
    {
        offset = Vector2Int.zero;
        var from = leader.GridAddress;
        var to = entry.GridAddress;
        if (from == null || to == null)
        {
            return false;
        }

        var isReference = leader.GridView.Grid is ReferenceGrid;
        if (from.Grid.IsSame(to.Grid) && !isReference)
        {
            var start = from.LocationInGrid;
            var end = to.LocationInGrid;
            offset = new Vector2Int(end.x - start.x, end.y - start.y);
            return true;
        }

        if ((!isReference && !from.Grid.ParentItem.IsSame(to.Grid.ParentItem)) || leader.View == null || entry.View == null)
        {
            return false;
        }

        // Grids of one container lie next to each other, so the distance on screen gives the cells between them
        var cell = GridView.CELL_SIZE * (Vector2)leader.View.RectTransform.lossyScale;
        var first = leader.View.RectTransform.GetScreenRect();
        var second = entry.View.RectTransform.GetScreenRect();
        offset = new Vector2Int(
            Mathf.RoundToInt((second.xMin - first.xMin) / cell.x),
            Mathf.RoundToInt((first.yMax - second.yMax) / cell.y)
        );
        return true;
    }

    private static void CreateGhosts(List<SelectedItem> entries)
    {
        var dragged = _draggedView.transform;
        _ghosts = new GameObject("MultiSelectGhosts").AddComponent<RectTransform>();
        _ghosts.SetParent(dragged.parent, false);
        _ghosts.SetSiblingIndex(dragged.GetSiblingIndex() + 1);

        var leaderSize = GetPixelSize(entries[0]);
        Vector2 next = new(leaderSize.x + Gap, 0f);
        var rowHeight = leaderSize.y;
        var followers = entries.GetRange(1, entries.Count - 1);
        followers.Sort(ComparePosition);
        foreach (var entry in followers)
        {
            var size = GetPixelSize(entry);
            Vector2 corner;
            if (TryGetOffset(entry, out var offset))
            {
                corner = (Vector2)offset * GridView.CELL_SIZE;
            }
            else
            {
                if (next.x > leaderSize.x + Gap && next.x + size.x > RowWidth)
                {
                    next = new Vector2(0f, next.y + rowHeight + Gap);
                    rowHeight = 0f;
                }

                corner = next;
                next.x += size.x + Gap;
                rowHeight = Mathf.Max(rowHeight, size.y);
            }

            var center = corner + ((size - leaderSize) * 0.5f);
            AddGhost(entry, size, new Vector2(center.x, -center.y));
        }
    }

    private static int ComparePosition(SelectedItem a, SelectedItem b)
    {
        var first = GetPosition(a);
        var second = GetPosition(b);
        return first.y == second.y ? first.x.CompareTo(second.x) : first.y.CompareTo(second.y);
    }

    private static Vector2Int GetPosition(SelectedItem entry)
    {
        var location = entry.GridAddress?.LocationInGrid;
        return location == null ? Vector2Int.zero : new Vector2Int(location.x, location.y);
    }

    private static Vector2 GetPixelSize(SelectedItem entry)
    {
        var address = entry.GridAddress;
        var rotation = address == null ? ItemRotation.Horizontal : address.LocationInGrid.r;
        return ((Vector2)entry.Item.GetCells(rotation) * GridView.CELL_SIZE) + Vector2.one;
    }

    private static void AddGhost(SelectedItem entry, Vector2 size, Vector2 position)
    {
        var ghost = new GameObject("Ghost").AddComponent<RectTransform>();
        ghost.SetParent(_ghosts, false);
        ghost.sizeDelta = size;
        ghost.anchoredPosition = position;
        DragPanel.AddPanel(ghost, entry.Item);
        AddIcon(entry, ghost);
        DragPanel.AddBorder(ghost, _draggedView);
    }

    private static void AddIcon(SelectedItem entry, Transform parent)
    {
        var sprite = ItemViewFactory.LoadItemIcon(entry.Item).Sprite;
        if (sprite == null)
        {
            return;
        }

        var image = new GameObject("Image").AddComponent<Image>();
        image.transform.SetParent(parent, false);
        image.raycastTarget = false;
        image.sprite = sprite;
        image.rectTransform.sizeDelta = (Vector2)entry.Item.GetCells(ItemRotation.Horizontal) * GridView.CELL_SIZE;
        var address = entry.GridAddress;
        image.transform.localRotation =
            address == null || address.LocationInGrid.r == ItemRotation.Horizontal
                ? ItemViewFactory.HorizontalRotation
                : ItemViewFactory.VerticalRotation;
    }
}
