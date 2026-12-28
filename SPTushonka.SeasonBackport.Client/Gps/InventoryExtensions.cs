using System.Collections.Generic;
using EFT.InventoryLogic;

namespace SPTushonka.SeasonBackport.Gps;

internal static class InventoryExtensions
{
    extension(InventoryController controller)
    {
        public List<Item> GetSpecItems()
        {
            List<Item> items = [];
            var pockets = controller.Inventory.Equipment.GetSlot(EquipmentSlot.Pockets).ContainedItem?.TryCast<Pockets>();
            if (pockets == null)
            {
                return items;
            }

            foreach (var slot in pockets.Slots)
            {
                if (slot.ContainedItem != null)
                {
                    items.Add(slot.ContainedItem);
                }
            }

            return items;
        }
    }
}
