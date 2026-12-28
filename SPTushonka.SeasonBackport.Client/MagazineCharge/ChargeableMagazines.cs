using System.Collections.Generic;
using EFT.InventoryLogic;

namespace SPTushonka.SeasonBackport.MagazineCharge;

public static class ChargeableMagazines
{
    /// <summary>
    ///     Lists the magazines in the vest and pockets that still have room for the ammo
    /// </summary>
    /// <param name="inventory">Inventory that holds the magazines</param>
    /// <param name="ammo">Stack that would be loaded</param>
    /// <returns>The magazines in the order the inventory lists them</returns>
    public static List<Magazine> Find(InventoryController inventory, Ammo ammo)
    {
        List<Magazine> magazines = [];
        if (ammo == null || ammo.StackObjectsCount <= 0)
        {
            return magazines;
        }

        var equipment = inventory.Inventory.Equipment;
        var vest = equipment.GetSlot(EquipmentSlot.TacticalVest).ContainedItem;
        var pockets = equipment.GetSlot(EquipmentSlot.Pockets).ContainedItem;

        var reachable = new Il2CppSystem.Collections.Generic.List<Magazine>();
        inventory.GetReachableItemsOfTypeNonAlloc(reachable.Cast<Il2CppSystem.Collections.Generic.IList<Magazine>>());

        for (var i = 0; i < reachable.Count; i++)
        {
            var magazine = reachable[i];
            if ((IsInside(magazine, vest) || IsInside(magazine, pockets)) && CanTake(inventory, magazine, ammo))
            {
                magazines.Add(magazine);
            }
        }

        return magazines;
    }

    /// <summary>
    ///     Puts checked magazines first, the fullest of them at the front. The rest keep their order.
    /// </summary>
    /// <param name="inventory">Inventory that knows which magazines were checked</param>
    /// <param name="magazines">List to sort in place</param>
    public static void SortByMissingRounds(InventoryController inventory, List<Magazine> magazines)
    {
        List<Magazine> known = [];
        List<Magazine> unknown = [];

        foreach (var magazine in magazines)
        {
            if (!inventory.CheckedMagazine(magazine))
            {
                unknown.Add(magazine);
                continue;
            }

            var index = known.Count;
            while (index > 0 && MissingRounds(known[index - 1]) > MissingRounds(magazine))
            {
                index--;
            }

            known.Insert(index, magazine);
        }

        magazines.Clear();
        magazines.AddRange(known);
        magazines.AddRange(unknown);
    }

    /// <summary>
    ///     Whether one round of the ammo could be loaded into the magazine right now
    /// </summary>
    /// <param name="inventory">Inventory that would do the loading</param>
    /// <param name="magazine">Magazine to load</param>
    /// <param name="ammo">Stack to take the round from</param>
    /// <returns>True when the round fits</returns>
    public static bool CanTake(InventoryController inventory, Magazine magazine, Ammo ammo)
    {
        if (magazine == null || ammo == null || magazine.CurrentAddress == null || MissingRounds(magazine) <= 0)
        {
            return false;
        }

        if (magazine.IsMagazineWithBelt || IsInWeapon(magazine) || magazine.PinLockState == EItemPinLockState.Locked)
        {
            return false;
        }

        using (new ItemsLockBypass())
        {
            return inventory.Examined(magazine)
                && inventory.Examined(ammo)
                && magazine.CheckCompatibility(ammo)
                && !magazine.CheckAction(null).Failed
                && !magazine.Apply(inventory, ammo, 1, true).Failed;
        }
    }

    public static bool IsInWeapon(Magazine magazine)
    {
        var slot = magazine.CurrentAddress?.Container?.TryCast<Slot>();
        return slot != null && slot.ParentItem?.TryCast<Weapon>() != null;
    }

    public static int MissingRounds(Magazine magazine)
    {
        return magazine.MaxCount - magazine.Count;
    }

    private static bool IsInside(Item item, Item container)
    {
        return container != null && item.IsChildOf(container);
    }
}
