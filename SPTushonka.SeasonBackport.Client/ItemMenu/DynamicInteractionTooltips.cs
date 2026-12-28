using System.Collections.Generic;
using EFT.UI;

namespace SPTushonka.SeasonBackport.ItemMenu;

/// <summary>
///     Tooltips of the options in the open sub menu
/// </summary>
public static class DynamicInteractionTooltips
{
    private static readonly Dictionary<string, string> _tooltips = [];

    public static void SetTooltip(this DynamicContextInteraction interaction, string tooltip)
    {
        _tooltips[interaction.Id] = tooltip;
    }

    public static bool HasTooltip(this DynamicContextInteraction interaction, out string tooltip)
    {
        tooltip = null;
        var id = interaction.Id;
        return id != null && _tooltips.TryGetValue(id, out tooltip);
    }

    internal static void Clear()
    {
        _tooltips.Clear();
    }
}
