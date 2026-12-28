using EFT.UI.Screens;
using SPTushonka.SeasonBackport.MultiSelect;
using UnityEngine;

namespace EFT.UI;

/// <summary>
///     Selection of several items in the inventory of the hideout, the main menu and the scav loot screen
/// </summary>
public static class ItemMultiSelectController
{
    private static int _checkedFrame = -1;
    private static bool _isAvailable;

    public static bool IsAvailable
    {
        get
        {
            if (_checkedFrame != Time.frameCount)
            {
                _checkedFrame = Time.frameCount;
                _isAvailable = ItemUiContext.Instance != null && IsAllowedScreen();
            }

            return _isAvailable;
        }
    }

    public static void Update(ItemUiContext uiContext)
    {
        HoverHints.Update();
        if (!IsAvailable)
        {
            Clear();
            return;
        }

        MultiSelectDrag.Update();
        ReceiverHighlight.Update();
        if (!MultiSelectDrag.IsActive)
        {
            MultiSelectSelection.Refresh();
        }

        MultiSelectMarquee.Update(uiContext);
        MultiSelectSelection.ApplyColors();
        MultiSelectDiscard.Update();
    }

    public static void Clear()
    {
        if (MultiSelectMarquee.IsActive)
        {
            MultiSelectMarquee.Cancel();
        }

        if (MultiSelectDrag.IsActive)
        {
            MultiSelectDrag.Finish();
        }

        if (MultiSelectSelection.Count > 0)
        {
            MultiSelectSelection.Clear();
        }
    }

    private static bool IsAllowedScreen()
    {
        return EftScreenManager.Instance?.CurrentBaseScreenController switch
        {
            InventoryScreen.HideoutInventoryScreenController => true,
            InventoryScreen.LobbyInventoryScreenController lobby => lobby.CurrentTab == EInventoryTab.Gear,
            ScavengerInventoryScreen.ScavengerInventoryScreenController => true,
            _ => false,
        };
    }
}
