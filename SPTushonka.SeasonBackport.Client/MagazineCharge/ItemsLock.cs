using System;
using System.Collections.Generic;
using EFT.InventoryLogic;

namespace SPTushonka.SeasonBackport.MagazineCharge;

internal sealed class ItemsLock : IDisposable
{
    private static readonly List<ItemsLock> Locks = [];

    private readonly ItemController _controller;
    private readonly Item _first;
    private readonly Item _second;

    public ItemsLock(ItemController controller, Item first, Item second)
    {
        _controller = controller;
        _first = first;
        _second = second;

        // A player who dies before the hands come up never releases the lock
        Locks.RemoveAll(other => other._controller.Pointer != controller.Pointer);
        Locks.Add(this);
    }

    public static bool IsLocked(ItemController controller, Item item)
    {
        if (ItemsLockBypass.IsActive)
        {
            return false;
        }

        foreach (var itemsLock in Locks)
        {
            if (itemsLock._controller.Pointer == controller.Pointer && itemsLock.Holds(item))
            {
                return true;
            }
        }

        return false;
    }

    public void Dispose()
    {
        Locks.Remove(this);
    }

    private bool Holds(Item item)
    {
        return IsPartOf(item, _first) || IsPartOf(item, _second);
    }

    private static bool IsPartOf(Item item, Item locked)
    {
        return locked != null && (item.Pointer == locked.Pointer || item.IsChildOf(locked));
    }
}
