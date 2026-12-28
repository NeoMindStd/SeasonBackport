using EFT;
using EFT.InventoryLogic;
using EFT.UI;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class PlaceNames
{
    public static string Get(IOperationResult operation)
    {
        return operation switch
        {
            IToEmptyAddressResult move => Get(move.To),
            ITransferOrMergeResult merge => Get(merge.TargetItem?.CurrentAddress),
            _ => null,
        };
    }

    public static string Get(ItemAddress address)
    {
        if (address == null)
        {
            return null;
        }

        var parent = address.Container?.ParentItem;
        var area = GetAreaName(parent);
        if (area != null)
        {
            return area;
        }

        return address.Container is Slot slot ? slot.LocalizedName() : GetContainerName(parent);
    }

    private static string GetContainerName(Item container)
    {
        switch (container)
        {
            case null:
                return null;
            case SortingTable:
                return "UI/Inventory/SortTableButtonCaption".Localized();
            case Stash:
                return "Stash".Localized();
        }

        var name = container.LocalizedShortName();
        if (container.CurrentAddress?.Container is not Slot slot || slot.ParentItem is not InventoryEquipment)
        {
            return name;
        }

        var slotName = slot.LocalizedName();
        if (string.IsNullOrEmpty(name))
        {
            return slotName;
        }

        return string.IsNullOrEmpty(slotName) || slotName == name ? name : $"{name} ({slotName})";
    }

    private static string GetAreaName(Item container)
    {
        var stashes = ItemUiContext.Instance._inventoryController?.Inventory?.HideoutAreaStashes;
        if (container == null || stashes == null)
        {
            return null;
        }

        foreach (var area in stashes.Keys)
        {
            if (container.IsSame(stashes[area]))
            {
                return area.LocalizeAreaName();
            }
        }

        return null;
    }
}
