using System;
using EFT.InventoryLogic;
using EFT.UI;

namespace SPTushonka.SeasonBackport.ItemMenu;

/// <summary>
///     An entry of the item context menu that opens a sub menu
/// </summary>
/// <param name="button">Button value of the entry</param>
/// <param name="name">Name of the button value, which is also the locale key of the caption</param>
/// <param name="icon">Embedded sprite of the entry</param>
public sealed class ItemMenuEntry(EItemInfoButton button, string name, string icon)
{
    public EItemInfoButton Button { get; } = button;

    public string Name { get; } = name;

    public string Icon { get; } = icon;

    /// <summary>
    ///     Whether the menu lists the entry
    /// </summary>
    public required Func<ItemContextInteractionsSwitcher, bool> IsActive { get; init; }

    /// <summary>
    ///     Finds the locale key of the reason why the entry cannot be used, null when it can be used
    /// </summary>
    public required Func<ItemContextInteractionsSwitcher, string> GetError { get; init; }

    /// <summary>
    ///     Creates the sub menu
    /// </summary>
    public required Func<Item, ItemUiContext, BaseEmptyContextInteractions> CreateSubInteractions { get; init; }
}
