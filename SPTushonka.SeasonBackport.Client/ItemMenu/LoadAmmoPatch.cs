using System;
using System.Reflection;
using System.Threading.Tasks;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.MagazineCharge;

namespace SPTushonka.SeasonBackport.ItemMenu;

/// <summary>
///     Loading from the menu starts once the hands have put away the magazine they charge
/// </summary>
public class LoadAmmoPatch : ModulePatch
{
    private static bool _isResumed;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.LoadAmmoByType));
    }

    [PatchPrefix]
    public static bool PatchPrefix(
        ItemUiContext __instance,
        Magazine magazine,
        string ammoTemplateId,
        Il2CppSystem.Action callback,
        ref Il2CppSystem.Threading.Tasks.Task __result
    )
    {
        var inventory = __instance._inventoryController?.TryCast<Player.PlayerInventoryController>();
        if (_isResumed || inventory == null || !HasMagazineInHands(inventory.Player))
        {
            return true;
        }

        MagazineCharger.Cancel();
        __result = LoadLaterAsync(__instance, inventory, magazine, ammoTemplateId, callback).ToIl2Cpp();
        return false;
    }

    private static async Task LoadLaterAsync(
        ItemUiContext uiContext,
        Player.PlayerInventoryController inventory,
        Magazine magazine,
        string ammoTemplateId,
        Il2CppSystem.Action callback
    )
    {
        Func<bool> isReady = () => IsReady(inventory);
        await TasksExtensions.WaitUntil(isReady, default).AsManaged();
        _isResumed = true;
        Il2CppSystem.Threading.Tasks.Task load;
        try
        {
            load = uiContext.LoadAmmoByType(magazine, ammoTemplateId, callback);
        }
        finally
        {
            _isResumed = false;
        }

        await load.AsManaged();
    }

    private static bool IsReady(Player.PlayerInventoryController inventory)
    {
        var player = inventory.Player;
        return !player.HealthController.IsAlive || (!HasMagazineInHands(player) && !inventory.IsInventoryBlocked());
    }

    private static bool HasMagazineInHands(Player player)
    {
        return player.HandsController?.TryCast<MagazineChargeHandsController>() != null;
    }
}
