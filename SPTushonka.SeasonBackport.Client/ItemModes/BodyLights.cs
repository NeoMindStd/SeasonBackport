using EFT;
using EFT.InventoryLogic;

namespace SPTushonka.SeasonBackport.ItemModes;

internal static class BodyLights
{
    public static void Refresh(Player player, Item item)
    {
        if (player == null || player.PlayerBody == null)
        {
            return;
        }

        foreach (var slotView in player.PlayerBody.SlotViews._iteration)
        {
            var worn = slotView._slot.ContainedItem;
            var model = slotView.ParentedModel.Value;
            if (worn == null || model == null || !ItemModeSwitcher.IsPartOf(item, worn))
            {
                continue;
            }

            foreach (var controller in model.GetComponentsInChildren<TacticalComboVisualController>(true))
            {
                controller.UpdateBeams(player.IsYourPlayer);
            }
        }
    }
}
