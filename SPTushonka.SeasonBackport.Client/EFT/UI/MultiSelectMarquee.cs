using System.Collections.Generic;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using SPTushonka.SeasonBackport.MultiSelect;
using UnityEngine;
using UnityEngine.EventSystems;
using UnityEngine.UI;

namespace EFT.UI;

public static class MultiSelectMarquee
{
    private enum EPhase
    {
        Idle,
        Pressed,
        Open,
    }

    private static readonly List<Item> _added = [];
    private static Il2CppSystem.Collections.Generic.List<RaycastResult> _hits;
    private static EPhase _phase;
    private static GridItemView _pressedView;
    private static ScrollRect _scroll;
    private static Vector2 _start;

    public static bool IsOpen => _phase == EPhase.Open;
    public static bool IsActive => _phase != EPhase.Idle;

    public static void Update(ItemUiContext uiContext)
    {
        if (_phase != EPhase.Open && uiContext._dragItemContext != null)
        {
            Cancel();
            return;
        }

        switch (_phase)
        {
            case EPhase.Idle:
                WaitForPress(uiContext);
                break;
            case EPhase.Pressed:
                WaitForDistance(uiContext);
                break;
            default:
                Draw(uiContext);
                break;
        }
    }

    public static void Cancel()
    {
        _phase = EPhase.Idle;
        _pressedView = null;
        _scroll = null;
        _added.Clear();
        SelectionFrame.Hide();
        MultiSelectSelection.ResetLimitWarning();
    }

    private static void WaitForPress(ItemUiContext uiContext)
    {
        if (!Input.GetMouseButtonDown(0) || uiContext.MessageWindowActive || uiContext.ContextMenu.gameObject.activeInHierarchy)
        {
            return;
        }

        FindHits();
        if (InventoryModifiers.Shift)
        {
            if (CanStart())
            {
                Press();
            }

            return;
        }

        if (MultiSelectSelection.Count > 0 && !IsOverSelectedItem())
        {
            MultiSelectSelection.Clear();
        }
    }

    private static void Press()
    {
        var target = _hits[0].gameObject;
        var view = target.GetComponentInParent<GridItemView>();
        var gridView = target.GetComponentInParent<GridView>();
        Item root = null;
        if (view != null && view.Item != null)
        {
            root = MultiSelectSelection.GetRoot(view.Item);
        }
        else if (gridView != null && gridView.Grid != null && gridView.Grid is not ReferenceGrid)
        {
            root = MultiSelectSelection.GetRoot(gridView.Grid.ParentItem);
        }

        MultiSelectSelection.SetScope(root, MultiSelectSelection.FindWindow(target.transform));
        _pressedView = MultiSelectSelection.IsSelectable(view) ? view : null;
        _scroll = target.GetComponentInParent<ScrollRect>();
        _start = Input.mousePosition;
        if (_scroll != null && _scroll.content != null)
        {
            _start = _scroll.content.InverseTransformPoint(_start);
        }
        else
        {
            _scroll = null;
        }

        _phase = EPhase.Pressed;
    }

    private static void WaitForDistance(ItemUiContext uiContext)
    {
        if (!Input.GetMouseButton(0))
        {
            if (_pressedView != null && !InventoryModifiers.Ctrl && !InventoryModifiers.Alt)
            {
                MultiSelectSelection.Toggle(_pressedView);
            }

            Cancel();
            return;
        }

        if (!InventoryModifiers.Shift)
        {
            Cancel();
            return;
        }

        float threshold = EventSystem.current.pixelDragThreshold;
        if (((Vector2)Input.mousePosition - GetStart()).sqrMagnitude >= threshold * threshold)
        {
            _phase = EPhase.Open;
            Draw(uiContext);
        }
    }

    private static void Draw(ItemUiContext uiContext)
    {
        var box = GetBox();
        Collect(box);
        if (Input.GetMouseButton(0) && InventoryModifiers.Shift)
        {
            SelectionFrame.Show(uiContext, Clip(box));
            return;
        }

        MultiSelectSelection.RemoveNested();
        Cancel();
    }

    private static void Collect(Rect box)
    {
        for (var i = _added.Count - 1; i >= 0; i--)
        {
            var entry = MultiSelectSelection.Find(_added[i]);
            if (entry == null)
            {
                _added.RemoveAt(i);
            }
            else if (entry.View != null && !entry.View.RectTransform.GetScreenRect().Overlaps(box))
            {
                MultiSelectSelection.Remove(entry);
                _added.RemoveAt(i);
            }
        }

        foreach (var view in MultiSelectSelection.GetViews())
        {
            if (view.Item == null || MultiSelectSelection.Find(view.Item) != null || !view.RectTransform.GetScreenRect().Overlaps(box))
            {
                continue;
            }

            if (!MultiSelectSelection.IsSelectable(view) || !MultiSelectSelection.IsInScope(view))
            {
                continue;
            }

            if (!MultiSelectSelection.TryAdd(view))
            {
                return;
            }

            _added.Add(view.Item);
        }
    }

    private static Vector2 GetStart()
    {
        return _scroll == null ? _start : _scroll.content.TransformPoint(_start);
    }

    private static Rect GetBox()
    {
        var start = GetStart();
        Vector2 end = Input.mousePosition;
        var min = Vector2.Min(start, end);
        return new Rect(min, Vector2.Max(start, end) - min);
    }

    private static Rect Clip(Rect box)
    {
        if (_scroll == null)
        {
            return box;
        }

        var viewport = _scroll.viewport == null ? _scroll.GetComponent<RectTransform>() : _scroll.viewport;
        var bounds = viewport.GetScreenRect();
        var min = Vector2.Max(box.min, bounds.min);
        return new Rect(min, Vector2.Max(Vector2.Min(box.max, bounds.max) - min, Vector2.zero));
    }

    private static void FindHits()
    {
        _hits ??= new Il2CppSystem.Collections.Generic.List<RaycastResult>();
        _hits.Clear();
        PointerEventData pointer = new(EventSystem.current) { position = Input.mousePosition };
        EventSystem.current.RaycastAll(pointer, _hits);
    }

    private static bool IsOverSelectedItem()
    {
        for (var i = 0; i < _hits.Count; i++)
        {
            var view = _hits[i].gameObject.GetComponentInParent<GridItemView>();
            if (view != null && MultiSelectSelection.Find(view.Item) != null)
            {
                return true;
            }
        }

        return false;
    }

    private static bool CanStart()
    {
        if (_hits.Count == 0 || HasOtherDragHandler(_hits[0].gameObject))
        {
            return false;
        }

        for (var i = 0; i < _hits.Count; i++)
        {
            var hit = _hits[i].gameObject;
            var view = hit.GetComponentInParent<GridItemView>();
            if (view == null)
            {
                if (hit.GetComponentInParent<Selectable>() != null)
                {
                    return false;
                }
            }
            else if (view._selectableContext != null && view._selectableContext.IsActive(out _))
            {
                return false;
            }
        }

        return true;
    }

    private static bool HasOtherDragHandler(GameObject target)
    {
        while (target != null)
        {
            var handler = ExecuteEvents.GetEventHandler<IDragHandler>(target);
            if (handler == null)
            {
                return false;
            }

            if (handler.GetComponent<MouseEventPropagator>() == null)
            {
                return handler.GetComponent<ScrollRect>() == null && handler.GetComponent<ItemView>() == null;
            }

            var parent = handler.transform.parent;
            target = parent == null ? null : parent.gameObject;
        }

        return false;
    }
}
