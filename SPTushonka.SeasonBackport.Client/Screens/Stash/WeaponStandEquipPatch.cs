using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Stash;

public class WeaponStandEquipPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.PropertyGetter(
            typeof(TransferItemHideoutAreaStashContextInteractions),
            nameof(TransferItemHideoutAreaStashContextInteractions.AvailableInteractions)
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(TransferItemHideoutAreaStashContextInteractions __instance, ref IEnumerable<EItemInfoButton> __result)
    {
        if (__instance._isPlayerStash || !IsOnWeaponStand(__instance))
        {
            return;
        }

        var buttons = new List<EItemInfoButton>(__result);
        buttons.Insert(buttons.IndexOf(EItemInfoButton.Inspect) + 1, EItemInfoButton.Equip);
        __result = buttons.Cast<IEnumerable<EItemInfoButton>>();
    }

    private static bool IsOnWeaponStand(TransferItemHideoutAreaStashContextInteractions menu)
    {
        var root = menu.Item.GetRootItem();
        var stashes = menu.ItemUiContext._inventoryController.Inventory.HideoutAreaStashes;
        return IsStash(stashes, EAreaType.WeaponStand, root) || IsStash(stashes, EAreaType.WeaponStandSecondary, root);
    }

    private static bool IsStash(Dictionary<EAreaType, CompoundItem> stashes, EAreaType area, Item root)
    {
        return stashes.TryGetValue(area, out var stash) && stash.Pointer == root.Pointer;
    }
}
