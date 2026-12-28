using BepInEx.Logging;
using EFT.InventoryLogic;
using EFT.UI;
using SPTushonka.SeasonBackport.ItemMenu;

namespace SPTushonka.SeasonBackport.ItemModes;

internal static class ItemModesFeature
{
    public static ManualLogSource Log { get; private set; }

    public static void Enable(ManualLogSource log)
    {
        Log = log;
        ItemModeTemplates.Watch();
        ItemMenuEntries.Add(
            EItemInfoButton.Disassemble,
            new ItemMenuEntry(ItemModeButton.SightMode, "SightMode", "ItemModes.SightMode")
            {
                IsActive = switcher => SightModeContextInteractions.HasAnySelectableMode(switcher._item, out _),
                GetError = switcher =>
                    SightModeContextInteractions.HasSingleSelectableMode(switcher._item, out _)
                        ? null
                        : "InventoryErrors/SightModulesConflict",
                CreateSubInteractions = (item, uiContext) => new SightModeContextInteractions(item, uiContext),
            },
            new ItemMenuEntry(ItemModeButton.FireMode, "FireMode", "ItemModes.FireMode")
            {
                IsActive = switcher => FireModeContextInteractions.CanChangeFireMode(switcher._item),
                GetError = GetFireModeError,
                CreateSubInteractions = (item, uiContext) => new FireModeContextInteractions(item, uiContext),
            },
            new ItemMenuEntry(ItemModeButton.LightMode, "LightMode", "ItemModes.LightMode")
            {
                IsActive = switcher => LightModeContextInteractions.HasAnySelectableMode(switcher._item, out _),
                GetError = switcher =>
                    LightModeContextInteractions.HasSingleSelectableMode(switcher._item, out _)
                        ? null
                        : "InventoryErrors/LightModulesConflict",
                CreateSubInteractions = (item, uiContext) => new LightModeContextInteractions(item, uiContext),
            },
            new ItemMenuEntry(ItemModeButton.LaserMode, "LaserMode", "ItemModes.LaserMode")
            {
                IsActive = switcher => LaserModeContextInteractions.HasAnySelectableMode(switcher._item, out _),
                GetError = switcher =>
                    LaserModeContextInteractions.HasSingleSelectableMode(switcher._item, out _)
                        ? null
                        : "InventoryErrors/LaserModulesConflict",
                CreateSubInteractions = (item, uiContext) => new LaserModeContextInteractions(item, uiContext),
            }
        );
        new SkipFireModeAnimationPatch().Enable();
        new SkipModToggleAnimationPatch().Enable();
    }

    private static string GetFireModeError(ItemContextInteractionsSwitcher switcher)
    {
        if (!switcher.CanModifyItem(out var error))
        {
            return error.Error;
        }

        return switcher._item is Weapon weapon && weapon.MalfState.State != Weapon.EMalfunctionState.None ? "WeaponMalfunction" : null;
    }
}
