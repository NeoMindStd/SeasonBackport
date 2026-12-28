using System.Globalization;
using EFT.InventoryLogic;
using EFT.UI;
using Il2CppSystem.Collections.Generic;

namespace SPTushonka.SeasonBackport.ItemMenu;

/// <summary>
///     The entries this plugin adds to the item context menu
/// </summary>
public static class ItemMenuEntries
{
    private static readonly System.Collections.Generic.Dictionary<EItemInfoButton, ItemMenuEntry> Entries = [];
    private static readonly List<EItemInfoButton> Added = new();

    internal static IEnumerable<EItemInfoButton> Buttons { get; } = Added.Cast<IEnumerable<EItemInfoButton>>();

    /// <summary>
    ///     Adds entries in front of a button, or at the end when the menu does not have it
    /// </summary>
    /// <param name="before">Button the entries go in front of</param>
    /// <param name="entries">Entries to add</param>
    public static void Add(EItemInfoButton before, params ItemMenuEntry[] entries)
    {
        if (Entries.Count == 0)
        {
            new ItemMenuActivePatch().Enable();
            new ItemMenuInteractivePatch().Enable();
            new ItemMenuSubMenuListPatch().Enable();
            new ItemMenuSubMenuPatch().Enable();
            new ItemMenuClickPatch().Enable();
            new ItemMenuCaptionPatch().Enable();
            new ItemMenuTooltipPatch().Enable();
            new LoadAmmoPatch().Enable();
        }

        var buttons = new List<EItemInfoButton>(InventoryItemContextInteractions._interactions);
        var position = buttons.IndexOf(before);
        if (position < 0)
        {
            position = buttons.Count;
        }

        foreach (var entry in entries)
        {
            Entries[entry.Button] = entry;
            Added.Add(entry.Button);
            buttons.Insert(position++, entry.Button);
        }

        InventoryItemContextInteractions._interactions = buttons.Cast<IEnumerable<EItemInfoButton>>();
    }

    internal static ItemMenuEntry Find(EItemInfoButton button)
    {
        return Entries.TryGetValue(button, out var entry) ? entry : null;
    }

    internal static ItemMenuEntry Find(string key)
    {
        return int.TryParse(key, NumberStyles.None, CultureInfo.InvariantCulture, out var value) ? Find((EItemInfoButton)value) : null;
    }
}
