using EFT.UI.Matchmaker;

namespace SPTushonka.SeasonBackport.Screens.Loading;

internal static class KeyBindingBanner
{
    private static BannerWithToggle _added;

    public static void Remember(MatchmakerBannersPanel panel)
    {
        var banners = panel._locationBanners;
        _added = banners.Count == 1 ? banners[0] : null;
    }

    // The panel selects its first banner once all of them exist
    public static BannerWithToggle MoveToEnd(MatchmakerBannersPanel panel, BannerWithToggle selected)
    {
        var added = _added;
        var banners = panel._locationBanners;
        if (added == null || selected == null || selected.Pointer != added.Pointer || banners.Count < 2)
        {
            return selected;
        }

        _added = null;
        banners.RemoveAt(0);
        banners.Add(added);
        added.Toggle.transform.SetAsLastSibling();
        return banners[0];
    }
}
