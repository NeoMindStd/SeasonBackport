using System;
using System.Collections.Generic;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using SPTushonka.SeasonBackport.MultiSelect;
using UnityEngine;

namespace EFT.UI;

public static class MultiSelectSelection
{
    private const int Limit = 50;

    private static readonly List<SelectedItem> _items = [];
    private static readonly Dictionary<IntPtr, SelectedItem> _byItem = [];
    private static readonly Dictionary<IntPtr, GridItemView> _views = [];
    private static bool _viewsChanged;
    private static bool _limitShown;
    private static bool _hasWindow;

    public static int Count => _items.Count;
    public static IReadOnlyList<SelectedItem> Items => _items;
    public static int Revision { get; private set; }
    public static Item Root { get; private set; }
    public static Component Window { get; private set; }

    public static SelectedItem Find(Item item)
    {
        return item == null ? null : _byItem.GetValueOrDefault(item.Pointer);
    }

    public static bool IsPack(Item item)
    {
        return ItemMultiSelectController.IsAvailable && _items.Count > 1 && Find(item) != null;
    }

    public static bool CanLead(Item item)
    {
        return IsPack(item) && !IsNested(item);
    }

    public static List<SelectedItem> GetMovable(Item leader)
    {
        List<SelectedItem> movable = [];
        foreach (var entry in _items)
        {
            if (IsNested(entry.Item))
            {
                continue;
            }

            if (entry.Item.IsSame(leader))
            {
                movable.Insert(0, entry);
            }
            else
            {
                movable.Add(entry);
            }
        }

        return movable;
    }

    public static void SetScope(Item root, Component window)
    {
        if (_items.Count > 0 && Window == window && (root == null || root.IsSame(Root)))
        {
            return;
        }

        Clear();
        Root = root;
        Window = window;
        _hasWindow = window != null;
    }

    public static bool IsInScope(GridItemView view)
    {
        return FindWindow(view) == Window && (Root == null || GetRoot(view.Item).IsSame(Root));
    }

    public static void Toggle(GridItemView view)
    {
        var entry = Find(view.Item);
        if (entry != null)
        {
            Remove(entry);
        }
        else if (IsSelectable(view) && IsInScope(view))
        {
            TryAdd(view);
        }
    }

    public static bool TryAdd(GridItemView view)
    {
        if (_items.Count >= Limit)
        {
            if (!_limitShown)
            {
                _limitShown = true;
                var text = MultiSelectTexts.Format(MultiSelectTexts.SelectionLimit, MultiSelectTexts.Highlight(Limit));
                NotificationManager.DisplaySingletonWarningNotification(text);
            }

            return false;
        }

        SelectedItem entry = new(view);
        Root ??= GetRoot(entry.Item);
        _items.Add(entry);
        _byItem[entry.Item.Pointer] = entry;
        Revision++;
        return true;
    }

    public static void Deselect(Item item)
    {
        var entry = Find(item);
        if (entry != null)
        {
            Remove(entry);
        }
    }

    public static void Remove(SelectedItem entry)
    {
        _items.Remove(entry);
        _byItem.Remove(entry.Item.Pointer);
        Revision++;
        ResetColor(entry.View);
    }

    public static void RemoveNested()
    {
        for (var i = _items.Count - 1; i >= 0; i--)
        {
            if (IsNested(_items[i].Item))
            {
                Remove(_items[i]);
            }
        }
    }

    public static void ResetLimitWarning()
    {
        if (_items.Count < Limit)
        {
            _limitShown = false;
        }
    }

    public static void Clear()
    {
        if (_items.Count > 0)
        {
            Revision++;
        }

        foreach (var entry in _items)
        {
            ResetColor(entry.View);
        }

        _items.Clear();
        _byItem.Clear();
        _limitShown = false;
        _hasWindow = false;
        Root = null;
        Window = null;
    }

    public static void Refresh()
    {
        if (_items.Count == 0)
        {
            return;
        }

        if (_hasWindow && (Window == null || !Window.gameObject.activeInHierarchy))
        {
            Clear();
            return;
        }

        AttachViews();
        for (var i = _items.Count - 1; i >= 0; i--)
        {
            if (!IsValid(_items[i]))
            {
                Remove(_items[i]);
            }
        }
    }

    public static void ApplyColors()
    {
        foreach (var entry in _items)
        {
            if (entry.View == null)
            {
                continue;
            }

            var panel = entry.View.ColorPanel;
            var color = entry.View.SelectedColor;
            if (panel.color != color)
            {
                panel.color = color;
            }
        }
    }

    public static void Register(GridItemView view)
    {
        _views[view.Pointer] = view;
        _viewsChanged = true;
    }

    public static void Unregister(ItemView view)
    {
        if (!_views.Remove(view.Pointer))
        {
            return;
        }

        foreach (var entry in _items)
        {
            if (entry.View == view)
            {
                entry.View = null;
                ResetColor((GridItemView)view);
                return;
            }
        }
    }

    public static List<GridItemView> GetViews()
    {
        List<GridItemView> views = [];
        List<IntPtr> destroyed = [];
        foreach (var pair in _views)
        {
            if (pair.Value == null)
            {
                destroyed.Add(pair.Key);
            }
            else
            {
                views.Add(pair.Value);
            }
        }

        foreach (var pointer in destroyed)
        {
            _views.Remove(pointer);
        }

        return views;
    }

    public static bool IsSelectable(GridItemView view)
    {
        return CanSelect(view) && !MoveRunner.IsLocked(view.Item);
    }

    private static bool CanSelect(GridItemView view)
    {
        if (!IsInventoryView(view) || !view.gameObject.activeInHierarchy)
        {
            return false;
        }

        var item = view.Item;
        if (item is CollectiveItem || item.PinLockState == EItemPinLockState.Locked || item.CurrentAddress == null)
        {
            return false;
        }

        if (!view.IsSearched || view.IsFilteredOut.Value || view.IsDisabledDrag.Value || view.RemoveError.Value != null)
        {
            return false;
        }

        if (view.ItemOwner is ItemController owner && owner.Locked)
        {
            return false;
        }

        return view.ItemContext.DragAvailable && item.CheckAction(null).Succeeded;
    }

    public static bool IsInventoryView(GridItemView view)
    {
        return view != null
            && view.Item != null
            && view.ItemContext != null
            && view.ItemContext.ViewType is EItemViewType.Inventory or EItemViewType.ScavInventory
            && view.Container is GridView;
    }

    public static Component FindWindow(Component child)
    {
        Component window = child.GetComponentInParent<GridWindow>();
        if (window == null)
        {
            window = child.GetComponentInParent<PaginationWindow>();
        }

        if (window == null)
        {
            window = child.GetComponentInParent<SortingTableWindow>();
        }

        return window;
    }

    public static Item GetRoot(Item item)
    {
        var inventory = ItemUiContext.Instance._inventoryController?.Inventory;
        while (true)
        {
            if (
                inventory != null
                && (item.IsSame(inventory.Equipment) || item.IsSame(inventory.Stash) || item.IsSame(inventory.SortingTable))
            )
            {
                return item;
            }

            var parent = item.GetParentItem();
            if (parent == null)
            {
                return item;
            }

            item = parent;
        }
    }

    private static bool IsNested(Item item)
    {
        for (var parent = item.GetParentItem(); parent != null; parent = parent.GetParentItem())
        {
            if (Find(parent) != null)
            {
                return true;
            }
        }

        return false;
    }

    private static bool IsValid(SelectedItem entry)
    {
        if (entry.IsMoved || entry.Item.PinLockState == EItemPinLockState.Locked || !GetRoot(entry.Item).IsSame(Root))
        {
            return false;
        }

        return entry.View == null || !entry.View.gameObject.activeInHierarchy || CanSelect(entry.View);
    }

    // The game creates and removes views while the player scrolls
    private static void AttachViews()
    {
        if (!_viewsChanged)
        {
            return;
        }

        _viewsChanged = false;
        var missing = false;
        foreach (var entry in _items)
        {
            missing |= entry.View == null;
        }

        if (!missing)
        {
            return;
        }

        foreach (var view in GetViews())
        {
            var entry = Find(view.Item);
            if (entry != null && entry.View == null && IsInventoryView(view))
            {
                entry.View = view;
            }
        }
    }

    private static void ResetColor(GridItemView view)
    {
        if (view != null && view.Item != null)
        {
            view.UpdateColor();
        }
    }
}
