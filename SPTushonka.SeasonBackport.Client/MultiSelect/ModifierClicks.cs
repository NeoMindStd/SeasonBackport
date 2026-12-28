using EFT.InventoryLogic;
using EFT.UI;
using EFT.UI.DragAndDrop;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class ModifierClicks
{
    /// <summary>
    ///     Run a left click with Ctrl, Alt or Shift held
    /// </summary>
    /// <param name="view">Clicked item</param>
    /// <returns>Whether the click is done</returns>
    public static bool TryHandle(ItemView view)
    {
        var uiContext = view.ItemUiContext;
        if (uiContext == null || !view.IsSearched)
        {
            return true;
        }

        var context = view.ItemContext;
        if (InventoryModifiers.Ctrl)
        {
            // Items in messages always go to the stash
            if (view.ItemOwner?.OwnerType == EOwnerType.Mail)
            {
                return false;
            }

            if (!MultiSelectQuickMove.TryHandleHotkey(uiContext, context))
            {
                QuickMove.Run(uiContext, context, view.ItemController);
                return true;
            }
        }
        else if (InventoryModifiers.Alt)
        {
            if (!MultiSelectQuickMove.TryHandleEquip(uiContext, context))
            {
                uiContext.GetItemContextInteractions(context).ExecuteInteraction(EItemInfoButton.Equip);
            }
        }
        else
        {
            if (view.IsBeingLoadedMagazine.Value || view.IsBeingUnloadedMagazine.Value)
            {
                view.ItemController.StopProcesses();
            }

            return true;
        }

        uiContext.Tooltip.Close();
        return true;
    }
}
