using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class PlacementHighlight
{
    private static readonly Color _fillColor = new(1f, 0.9216f, 0.0157f, 0.1961f);
    private static readonly List<Image> _panels = [];

    public static void Show(GridView gridView, DragItemContext leader, ItemContext itemContext)
    {
        Hide();
        var plan = MultiSelectPlacement.Create(new DropTarget(gridView, itemContext), leader);
        ShowReason(gridView._itemUiContext, plan);
        gridView.HideHighlightPanel();
        if (plan.IsAlreadyThere)
        {
            return;
        }

        var color = GridView.ValidMoveColor;
        List<RectInt> areas = [];
        if (plan.Fits && plan.IsFill)
        {
            color = _fillColor;
            AddFreeCells(gridView, plan, areas);
        }
        else if (!plan.Fits || plan.Target.Receiver == null)
        {
            color = plan.Fits ? color : GridView.InvalidOperationColor;
            AddFormation(plan, areas);
        }

        if (plan.Formation.Count == 0 && (plan.IsFill || !plan.Fits))
        {
            AddLeader(gridView, leader, areas);
        }

        foreach (var area in areas)
        {
            AddPanel(gridView, area, color);
        }

        if (plan.Fits && !plan.IsFill)
        {
            Stretch(gridView, areas);
        }
    }

    public static void Show(SlotView slotView, DragItemContext leader, ItemContext itemContext)
    {
        slotView.OnItemHoverField?.Invoke(leader);
        var plan = MultiSelectPlacement.Create(new DropTarget(slotView, itemContext), leader);
        ShowReason(slotView.ItemUiContext, plan);

        var color = plan.Fits ? SlotView._validMoveColor : SlotView._invalidOperationColor;
        SetColor(slotView._emptyBorder, color);
        SetColor(slotView.FullBorder, color);
        SetColor(slotView._selectedBorder, color);
    }

    public static void Hide()
    {
        foreach (var panel in _panels)
        {
            if (panel != null)
            {
                Object.Destroy(panel.gameObject);
            }
        }

        _panels.Clear();
    }

    private static void ShowReason(ItemUiContext uiContext, MultiSelectPlacement plan)
    {
        if (!plan.Fits && plan.Error != null)
        {
            uiContext.Tooltip.Show($"<color=red>{GetReason(plan)}</color>");
        }
        else if (uiContext.Tooltip.isActiveAndEnabled)
        {
            uiContext.Tooltip.Close();
        }
    }

    private static string GetReason(MultiSelectPlacement plan)
    {
        return MultiSelectTexts.Format(
            MultiSelectTexts.CannotPlaceReason,
            plan.ErrorItem.ShortName.Localized(),
            MultiSelectErrors.Describe(plan.Error)
        );
    }

    private static void AddFormation(MultiSelectPlacement plan, List<RectInt> areas)
    {
        foreach (var place in plan.Formation)
        {
            areas.Add(place.Area);
        }
    }

    private static void AddLeader(GridView gridView, DragItemContext leader, List<RectInt> areas)
    {
        var location = gridView.CalculateItemLocation(leader);
        if (location != null)
        {
            areas.Add(new RectInt(new Vector2Int(location.x, location.y), leader.Item.GetCells(location.r)));
        }
    }

    private static void AddFreeCells(GridView gridView, MultiSelectPlacement plan, List<RectInt> areas)
    {
        GridCells cells = new(gridView.Grid, MultiSelectSelection.Items);
        foreach (var place in plan.Formation)
        {
            for (var y = place.Area.yMin; y < place.Area.yMax; y++)
            {
                var start = place.Area.xMin;
                for (var x = start; x <= place.Area.xMax; x++)
                {
                    if (x < place.Area.xMax && cells.IsFree(x, y))
                    {
                        continue;
                    }

                    if (x > start)
                    {
                        areas.Add(new RectInt(start, y, x - start, 1));
                    }

                    start = x + 1;
                }
            }
        }
    }

    private static void Stretch(GridView gridView, List<RectInt> areas)
    {
        if (gridView is not AutoResizableGridView)
        {
            return;
        }

        var grid = gridView.Grid;
        var width = grid.GridWidth;
        var height = grid.GridHeight;
        foreach (var area in areas)
        {
            width = grid.CanStretchHorizontally ? Mathf.Max(width, area.xMax) : width;
            height = grid.CanStretchVertically ? Mathf.Max(height, area.yMax) : height;
        }

        if (width > grid.GridWidth || height > grid.GridHeight)
        {
            grid.ClampSize(width, height, false);
        }
    }

    private static void AddPanel(GridView gridView, RectInt area, Color color)
    {
        var min = Vector2Int.Max(area.min, Vector2Int.zero);
        var max = Vector2Int.Min(area.max, new Vector2Int(gridView.Grid.GridWidth, gridView.Grid.GridHeight));
        if (min.x >= max.x || min.y >= max.y)
        {
            return;
        }

        var template = gridView._highlightPanel;
        var panel = Object.Instantiate(template, template.transform.parent, false);
        panel.gameObject.SetActive(true);
        panel.transform.SetSiblingIndex(template.transform.GetSiblingIndex() + 1);
        panel.raycastTarget = false;
        panel.color = color;

        var rect = panel.rectTransform;
        rect.localScale = Vector3.one;
        rect.localPosition = Vector3.zero;
        rect.pivot = Vector2.up;
        rect.anchorMin = Vector2.up;
        rect.anchorMax = Vector2.up;
        rect.anchoredPosition = new Vector2(min.x, -min.y) * GridView.CELL_SIZE;
        rect.sizeDelta = (Vector2)(max - min) * GridView.CELL_SIZE;
        _panels.Add(panel);
    }

    private static void SetColor(Image image, Color color)
    {
        if (image != null)
        {
            image.color = color;
        }
    }
}
