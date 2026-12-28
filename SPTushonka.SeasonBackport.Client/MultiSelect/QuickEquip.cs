using Comfort.Common;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class QuickEquip
{
    public static IResult GetAvailability(ItemUiContext uiContext, ItemContext context)
    {
        return uiContext.GetItemContextInteractions(context).IsInteractionAvailable(EItemInfoButton.Equip);
    }

    public static InventoryEquipment GetEquipment(ItemUiContext uiContext)
    {
        return uiContext._equipment ?? uiContext._inventoryController?.Inventory.Equipment;
    }

    public static bool TryFindSlot(InventoryEquipment equipment, Item item, out ItemAddress address, out Error error)
    {
        address = null;
        error = null;
        if (equipment.IsItemEquipped(item))
        {
            error = new StringError(MultiSelectTexts.AlreadyEquipped);
            return false;
        }

        address = equipment.FindSlotToPickUp(item);
        if (address != null && address.Container is Slot)
        {
            return true;
        }

        error = FindConflict(equipment, item) ?? new StringError(MultiSelectTexts.NoFreeSlot);
        return false;
    }

    private static Error FindConflict(InventoryEquipment equipment, Item item)
    {
        foreach (var slot in equipment.AllSlots)
        {
            slot.FindLocationForItem(item, out var error);
            if (error is Slot.ConflictingItemError or Slot.ConflictingSlotBlockedError or Slot.SlotBlockedError)
            {
                return error;
            }
        }

        return null;
    }
}
