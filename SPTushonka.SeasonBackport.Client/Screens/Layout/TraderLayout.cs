using EFT.UI;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Layout;

internal static class TraderLayout
{
    public static void Fit(TraderDealScreen screen)
    {
        FitStrip(screen._traderGridView._filterPanel?.TryCast<HandbookFilterPanel>());
        FitSellScrollbar(screen);
    }

    private static void FitStrip(HandbookFilterPanel strip)
    {
        if (strip == null)
        {
            return;
        }

        strip._tabTemplate._subgroupArrow.rectTransform.MoveTo(3.5f, 0f);
        strip._subTabsContainer.MoveTo(38f, 0f);
        strip._subTabsContainer.sizeDelta = new Vector2(41f, 0f);
    }

    private static void FitSellScrollbar(TraderDealScreen screen)
    {
        var scrollbar = screen._tradingTable.transform.Find("Trading Table/Vertical Scrollbar")?.TryCast<RectTransform>();
        var border = screen._barterSchemePanel.transform.Find("Scroll View/Border");
        if (scrollbar == null || border == null)
        {
            return;
        }

        scrollbar.MoveTo(9f, 1f);
        scrollbar.sizeDelta = new Vector2(10f, 1.67f);

        var copy = Object.Instantiate(border, scrollbar, false).Cast<RectTransform>();
        copy.SetAsFirstSibling();
        copy.Place(Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), Vector2.zero, Vector2.zero);
    }
}
