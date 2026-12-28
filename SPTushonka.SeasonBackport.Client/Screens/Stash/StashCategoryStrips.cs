using EFT.UI;
using EFT.UI.DragAndDrop;
using EFT.UI.Ragfair;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Stash;

internal static class StashCategoryStrips
{
    private static readonly Color _listColor = new Color32(19, 20, 20, 255);

    public static void Fit()
    {
        if (!MonoBehaviourSingleton<MenuUI>.Instantiated)
        {
            return;
        }

        var menu = MonoBehaviourSingleton<MenuUI>.Instance;
        var dealScreen = menu.TraderScreensGroup._traderDealScreen;
        var source = dealScreen._traderGridView._filterPanel?.TryCast<HandbookFilterPanel>();
        if (source == null || source._filterTabs != null && source._filterTabs.Length > 0)
        {
            return;
        }

        FitGrid(source, dealScreen._stashGridView);
        FitStashPanels(source, menu);

        if (MonoBehaviourSingleton<CommonUI>.Instantiated)
        {
            FitStashPanels(source, MonoBehaviourSingleton<CommonUI>.Instance);
        }

        if (MonoBehaviourSingleton<PreloaderUI>.Instantiated)
        {
            FitWindows(source, MonoBehaviourSingleton<PreloaderUI>.Instance);
        }

        if (MonoBehaviourSingleton<CommonUI>.Instantiated)
        {
            UseTraderPanel(source, dealScreen._traderGridView);
        }
    }

    private static void FitStashPanels(HandbookFilterPanel source, Component root)
    {
        foreach (var panel in root.GetComponentsInChildren<SimpleStashPanel>(true))
        {
            if (IsOldPanel(panel._filterPanel))
            {
                panel._filterPanel = Create(source, panel._filterPanel);
            }
        }
    }

    private static void FitWindows(HandbookFilterPanel source, Component root)
    {
        var search = root.GetComponentInChildren<StashSearchWindow>(true);
        if (search != null && IsOldPanel(search._filterPanel))
        {
            var strip = Create(source, search._filterPanel);
            strip.GetComponent<RectTransform>().Place(Vector2.zero, Vector2.zero, Vector2.one, Vector2.zero, Vector2.zero);
            search._filterPanel = strip;
        }

        var offer = root.GetComponentInChildren<AddOfferWindow>(true);
        if (offer == null)
        {
            return;
        }

        foreach (var grid in offer.GetComponentsInChildren<GridView>(true))
        {
            var strip = FitGrid(source, grid);
            if (strip != null)
            {
                strip.GetComponent<RectTransform>().Place(Vector2.zero, Vector2.up, Vector2.up, Vector2.zero, new Vector2(32f, 390.76f));
            }
        }
    }

    private static StashHandbookFilterPanel FitGrid(HandbookFilterPanel source, GridView grid)
    {
        if (!IsOldPanel(grid._filterPanel))
        {
            return null;
        }

        var strip = Create(source, grid._filterPanel);
        grid._filterPanel = strip;
        return strip;
    }

    private static bool IsOldPanel(FilterPanel panel)
    {
        return panel != null && panel.TryCast<HandbookFilterPanel>() == null;
    }

    private static StashHandbookFilterPanel Create(HandbookFilterPanel source, FilterPanel old)
    {
        var strip = Object.Instantiate(source.gameObject, old.transform.parent, false);
        strip.name = "StashFilterPanel";
        strip.transform.SetSiblingIndex(old.transform.GetSiblingIndex() + 1);
        old.gameObject.SetActive(false);

        var panel = strip.AddComponent<StashHandbookFilterPanel>();
        Replace(strip.GetComponent<HandbookFilterPanel>(), panel);

        strip.GetComponent<RectTransform>().Place(Vector2.zero, Vector2.up, Vector2.one, new Vector2(-4f, 0f), new Vector2(32f, 0f));
        MirrorTab(panel._tabTemplate);
        PlaceSubcategories(panel._subTabsContainer);
        return panel;
    }

    private static void UseTraderPanel(HandbookFilterPanel source, GridView grid)
    {
        if (source.TryCast<TraderHandbookFilterPanel>() != null)
        {
            return;
        }

        var panel = source.gameObject.AddComponent<TraderHandbookFilterPanel>();
        panel.RememberChoice = source.RememberChoice;
        Replace(source, panel);
        grid._filterPanel = panel;
    }

    private static void Replace(HandbookFilterPanel old, HandbookFilterPanel panel)
    {
        panel._tabTemplate = old._tabTemplate;
        panel._subTabsContainer = old._subTabsContainer;
        panel._hiddenSubGroupsContainer = old._hiddenSubGroupsContainer;
        panel._specialCategories = old._specialCategories;
        Object.DestroyImmediate(old);
    }

    private static void MirrorTab(HierarchyFilterTab tab)
    {
        var center = new Vector2(0.5f, 0.5f);
        Mirror(tab._normalVersion.GetComponent<RectTransform>(), center, Vector2.zero);
        Mirror(tab._selectedVersion.GetComponent<RectTransform>(), center, Vector2.zero);
        Mirror(tab._subgroupArrow.rectTransform, new Vector2(0f, 0.5f), new Vector2(-3f, 0f));
    }

    private static void Mirror(RectTransform rect, Vector2 anchor, Vector2 position)
    {
        rect.Place(anchor, anchor, new Vector2(0.5f, 0.5f), position, rect.sizeDelta);
        rect.localScale = new Vector3(-1f, 1f, 1f);
    }

    private static void PlaceSubcategories(RectTransform container)
    {
        container.Place(Vector2.zero, Vector2.up, Vector2.one, new Vector2(-5f, 0f), new Vector2(41f, 0f));
        container.GetComponent<VerticalLayoutGroup>().childAlignment = TextAnchor.UpperCenter;
        container.gameObject.AddComponent<ContentSizeFitter>().verticalFit = ContentSizeFitter.FitMode.PreferredSize;
        container.gameObject.AddComponent<Image>().color = _listColor;
    }
}
