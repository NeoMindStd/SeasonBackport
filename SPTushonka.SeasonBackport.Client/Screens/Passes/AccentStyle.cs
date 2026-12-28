using TMPro;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class AccentStyle
{
    private const string Name = "Accent";

    public static void Add()
    {
        var sheet = TMP_Settings.defaultStyleSheet;
        if (sheet.GetStyle(Name) == null)
        {
            sheet.styles.Add(new TMP_Style(Name, "<color=#83C5A9>", "</color>"));
            sheet.RefreshStyles();
        }
    }
}
