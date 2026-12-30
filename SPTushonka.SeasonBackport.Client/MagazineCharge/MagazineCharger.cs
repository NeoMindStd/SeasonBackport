using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;

namespace SPTushonka.SeasonBackport.MagazineCharge;

public static class MagazineCharger
{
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
        get
        {
            var controller = GetController(GamePlayerOwner.MyPlayer);
            return controller?.IsCharging() == true ? controller.QuickSlotSelectionItem : null;
        }
    }

    public static bool IsLoading(Ammo ammo)
    {
        return GetController(GamePlayerOwner.MyPlayer)?.IsLoadingWith(ammo) == true;
    }

    public static bool IsLoading(Magazine magazine)
    {
        return GetController(GamePlayerOwner.MyPlayer)?.IsSameCharge(magazine, false) == true;
    }

    public static bool IsUnloading(Magazine magazine)
    {
        return GetController(GamePlayerOwner.MyPlayer)?.IsSameCharge(magazine, true) == true;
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
        if (magazines.Count > 0 && GetController(player)?.IsSameCharge(magazines[0], false) == true)
        {
            return true;
        }

        if (!CanUseHands(player) || !IsCarried(player, ammo))
        {
            return false;
        }

        List<Magazine> queue = [];
        foreach (var magazine in magazines)
        {
            if (CanAnimateMagazineCharge(player, magazine) && ChargeableMagazines.CanTake(player.InventoryController, magazine, ammo))
            {
                queue.Add(magazine);
            }
        }

        if (queue.Count == 0)
        {
            return false;
        }

        StartMagazineCharge(player, queue[0], ammo, queue, false);
        return true;
    }

    /// <summary>
    ///     Unloads the magazine into the equipment
    /// </summary>
    /// <param name="player">Player who unloads</param>
    /// <param name="magazine">Magazine to empty</param>
    /// <returns>True when the unloading started or was already running</returns>
    public static bool TryUnload(Player player, Magazine magazine)
    {
        if (GetController(player)?.IsSameCharge(magazine, true) == true)
        {
            return true;
        }

        if (
            magazine.Count == 0
            || !CanUseHands(player)
            || !CanAnimateMagazineCharge(player, magazine)
            || !HasPlaceToUnload(player.InventoryController, magazine)
        )
        {
            return false;
        }

        StartMagazineCharge(player, magazine, null, [magazine], true);
        return true;
    }

    /// <summary>
    ///     Stops the current loading or unloading. The hands return to the previous item.
    /// </summary>
    public static void Cancel()
    {
        GetController(GamePlayerOwner.MyPlayer)?.Cancel();
    }

    internal static bool TryCancelMagazineCharge(Item item)
    {
        var controller = GetController(GamePlayerOwner.MyPlayer);
        if (controller?.Involves(item) != true)
        {
            return false;
        }

        controller.Cancel();
        return true;
    }

    internal static void RequestMagazineChargeFromHotkey(Player player, Ammo ammo)
    {
        if (GetController(player)?.IsLoadingWith(ammo) == true)
        {
            return;
        }

        var magazines = ChargeableMagazines.Find(player.InventoryController, ammo);
        ChargeableMagazines.SortByMissingRounds(player.InventoryController, magazines);
        TryLoad(player, ammo, magazines);
    }

    internal static void SendMagazineChargeState(Player player, MagazineChargeState state, string ammoTemplateId)
    {
        HandsChanged?.Invoke(player, state, ammoTemplateId);
    }

    private static MagazineChargeHandsController GetController(Player player)
    {
        return player?.HandsController?.TryCast<MagazineChargeHandsController>();
    }

    private static void StartMagazineCharge(Player player, Magazine magazine, Ammo ammo, List<Magazine> queue, bool isUnload)
    {
        var inventory = player.InventoryController.Cast<Player.PlayerInventoryController>();
        var itemsLock = inventory.LockItems(magazine, ammo);
        var roundTime = inventory.GetMagazineRoundTime(magazine, isUnload);
        player.HandsController?.TryCast<Player.MedsController>()?.SetOnUsedCallback(new Action<Result<IQuickUseItem>>(_ => { }));
        player.HandsChangingEventField?.Invoke();

        Player.QuickUseItemController CreateController()
        {
            var controller = MagazineChargeHandsController.CreateController(player, magazine, ammo, queue, isUnload, roundTime, itemsLock);
            SendMagazineChargeState(player, controller.State, controller.ChargeAmmoTemplateId);
            return controller;
        }

        void OnCompleted(Result<IQuickUseItem> result)
        {
            if (result.Failed)
            {
                itemsLock.Dispose();
            }
        }

        var process = new Player.Process<Player.QuickUseItemController, IQuickUseItem>(
            player,
            new Func<Player.QuickUseItemController>(CreateController),
            ammo,
            true
        );
        process.Proceed(null, new Action<Result<IQuickUseItem>>(OnCompleted), true);
    }

    private static bool CanUseHands(Player player)
    {
        return MagazineAnimations.IsLoaded
            && player.IsYourPlayer
            && player.InventoryController.TryCast<Player.PlayerInventoryController>() != null
            && player.HealthController.IsAlive
            && !player.InventoryController.IsChangingWeapon
            && (!player.IsInBufferZone || player.CanManipulateWithHandsInBufferZone);
    }

    private static bool CanAnimateMagazineCharge(Player player, Magazine magazine)
    {
        return IsCarried(player, magazine)
            && magazine.ReloadMagType == Weapon.EReloadMode.ExternalMagazine
            && !magazine.IsMagazineWithBelt
            && !ChargeableMagazines.IsInWeapon(magazine);
    }

    private static bool HasPlaceToUnload(InventoryController inventory, Magazine magazine)
    {
        var targets = new Il2CppSystem.Collections.Generic.List<CompoundItem>();
        targets.Add(inventory.Inventory.Equipment);
        return ItemManipulator
            .QuickFindAppropriatePlace(
                magazine.Cartridges.Last,
                inventory,
                targets.Cast<Il2CppSystem.Collections.Generic.IEnumerable<CompoundItem>>(),
                ItemManipulator.EMoveItemOrder.UnloadAmmo,
                true
            )
            .Succeeded;
    }

    private static bool IsCarried(Player player, Item item)
    {
        return item.CurrentAddress != null && item.IsChildOf(player.InventoryController.Inventory.Equipment);
    }
}
