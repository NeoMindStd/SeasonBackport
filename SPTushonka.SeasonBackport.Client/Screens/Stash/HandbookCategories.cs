using EFT.UI;

namespace SPTushonka.SeasonBackport.Screens.Stash;

internal static class HandbookCategories
{
    private static readonly string[] _ignoredEverywhere =
    [
        "5b619f1a86f77450a702a6f3",
        "6564b96a189fe36f356d177c",
        "6af2facef55bc796530ab157",
        "6af31f39a93832c705068322",
    ];

    public static void IgnoreCategories(this HandbookFilterPanel panel, params string[] ids)
    {
        var ignored = panel.IGNORING_CATEGORIES;
        ignored.Clear();
        foreach (var id in _ignoredEverywhere)
        {
            ignored.Add(id);
        }

        foreach (var id in ids)
        {
            ignored.Add(id);
        }
    }
}
