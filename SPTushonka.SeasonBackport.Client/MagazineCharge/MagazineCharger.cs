using System;
using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using Task = Il2CppSystem.Threading.Tasks.Task;

namespace SPTushonka.SeasonBackport.MagazineCharge;

public static class MagazineCharger
{
    private static ChargeSession _session;

    /// <summary>
    ///     Runs when the hands of a loading player start to show something else, first when they appear.
    ///     The text is the template id of the rounds, null while unloading
    /// </summary>
    public static event Action<Player, MagazineChargeState, string> HandsChanged;

    /// <summary>
    ///     The stack that is being loaded right now, or null
    /// </summary>
    public static Ammo AmmoInHands
    {
        get { return IsActive() ? _session.Ammo : null; }
    }

    internal static bool HasOwnSounds => _session?.IsProcessRunning == true;

    public static bool IsLoading(Ammo ammo)
    {
        return IsActive() && !_session.IsUnload && _session.Ammo.Pointer == ammo.Pointer;
    }

    public static bool IsUnloading(Magazine magazine)
    {
        return IsActive() && _session.IsUnload && _session.Magazines[0].Pointer == magazine.Pointer;
    }

    /// <summary>
    ///     Loads the ammo into the magazines, one after another
    /// </summary>
    /// <param name="player">Player who loads</param>
    /// <param name="ammo">Stack to take the rounds from</param>
    /// <param name="magazines">Magazines to fill, in this order</param>
    /// <returns>True when the loading started or was already running</returns>
    public static bool TryLoad(Player player, Ammo ammo, List<Magazine> magazines)
    {
        return IsLoading(ammo) || Begin(player, CreateLoadSession(player, ammo, magazines));
    }

    /// <summary>
    ///     Loads the ammo into the magazine
    /// </summary>
    /// <param name="player">Player who loads</param>
    /// <param name="ammo">Stack to take the rounds from</param>
    /// <param name="magazine">Magazine to fill</param>
    /// <returns>True when the loading started or was already running</returns>
    public static bool TryLoad(Player player, Ammo ammo, Magazine magazine)
    {
        return IsLoading(ammo) || Begin(player, CreateLoadSession(player, ammo, [magazine]));
    }

    /// <summary>
    ///     Unloads the magazine into the equipment
    /// </summary>
    /// <param name="player">Player who unloads</param>
    /// <param name="magazine">Magazine to empty</param>
    /// <returns>True when the unloading started or was already running</returns>
    public static bool TryUnload(Player player, Magazine magazine)
    {
        return IsUnloading(magazine) || Begin(player, CreateUnloadSession(player, magazine));
    }

    /// <summary>
    ///     Stops the current loading or unloading. The hands return to the previous item.
    /// </summary>
    public static void Cancel()
    {
        _session?.Cancel();
    }

    internal static void OnHandsChanged(Player player, MagazineChargeState state, string ammoTemplateId)
    {
        HandsChanged?.Invoke(player, state, ammoTemplateId);
    }

    internal static bool IsUsing(Item item)
    {
        return IsActive() && _session.Uses(item);
    }

    internal static bool IsLocked(InventoryController inventory, Item item)
    {
        return IsActive() && !ItemsLockBypass.IsActive && !_session.IsMovingRound && _session.Owns(inventory) && _session.Locks(item);
    }

    internal static void OnRoundWait(InventoryController inventory, Task wait)
    {
        if (Owns(inventory))
        {
            _session.RoundWait = wait;
        }
    }

    internal static bool Owns(InventoryController inventory)
    {
        return IsActive() && _session.Owns(inventory);
    }

    internal static bool TakeFirstRound(InventoryController inventory)
    {
        return Owns(inventory) && _session.TakeFirstRound();
    }

    internal static void Finish(ChargeSession session)
    {
        if (_session == session)
        {
            _session = null;
        }
    }

    private static bool Begin(Player player, ChargeSession session)
    {
        if (session == null || !MagazineAnimations.IsLoaded)
        {
            return false;
        }

        _session?.Cancel();
        _session = session;
        MagazineChargeHandsController.Take(player, session);
        return true;
    }

    private static bool IsActive()
    {
        return _session != null && !_session.IsCancelled;
    }

    private static ChargeSession CreateLoadSession(Player player, Ammo ammo, List<Magazine> magazines)
    {
        var inventory = player.InventoryController.TryCast<Player.PlayerInventoryController>();
        if (inventory == null || !CanUseHands(player) || !IsCarried(inventory, ammo))
        {
            return null;
        }

        List<Magazine> usable = [];
        foreach (var magazine in magazines)
        {
            if (CanHold(inventory, magazine) && ChargeableMagazines.CanTake(inventory, magazine, ammo))
            {
                usable.Add(magazine);
            }
        }

        return usable.Count == 0 ? null : new ChargeSession(inventory, ammo, usable);
    }

    private static ChargeSession CreateUnloadSession(Player player, Magazine magazine)
    {
        var inventory = player.InventoryController.TryCast<Player.PlayerInventoryController>();
        if (inventory == null || !CanUseHands(player) || !CanHold(inventory, magazine) || magazine.Count == 0)
        {
            return null;
        }

        return HasRoomFor(inventory, magazine.Cartridges.Last) ? new ChargeSession(inventory, magazine) : null;
    }

    private static bool HasRoomFor(Player.PlayerInventoryController inventory, Item round)
    {
        var targets = new Il2CppSystem.Collections.Generic.List<CompoundItem>();
        targets.Add(inventory.Inventory.Equipment);
        return ItemManipulator
            .QuickFindAppropriatePlace(
                round,
                inventory,
                targets.Cast<Il2CppSystem.Collections.Generic.IEnumerable<CompoundItem>>(),
                ItemManipulator.EMoveItemOrder.UnloadAmmo,
                true
            )
            .Succeeded;
    }

    private static bool CanUseHands(Player player)
    {
        return player.IsYourPlayer
            && player.HealthController.IsAlive
            && !player.InventoryController.IsChangingWeapon
            && (!player.IsInBufferZone || player.CanManipulateWithHandsInBufferZone);
    }

    private static bool IsCarried(InventoryController inventory, Item item)
    {
        return item.CurrentAddress != null && item.IsChildOf(inventory.Inventory.Equipment);
    }

    private static bool CanHold(InventoryController inventory, Magazine magazine)
    {
        return IsCarried(inventory, magazine)
            && magazine.ReloadMagType == Weapon.EReloadMode.ExternalMagazine
            && !magazine.IsMagazineWithBelt
            && !ChargeableMagazines.IsInWeapon(magazine);
    }
}
