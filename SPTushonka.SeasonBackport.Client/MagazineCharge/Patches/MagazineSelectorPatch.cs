using System;
using System.Collections.Generic;
using System.Reflection;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class MagazineSelectorPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(InventoryScreenQuickAccessPanel), nameof(InventoryScreenQuickAccessPanel.TryShowSelectors));
    }

    [PatchPrefix]
    public static bool Prefix(InventoryScreenQuickAccessPanel __instance, EBoundItem boundIndex, Item item, ref bool __result)
    {
        var ammo = item?.TryCast<Ammo>();
        if (ammo == null)
        {
            return true;
        }

        __result = TryOpen(__instance, boundIndex, ammo);
        return false;
    }

    private static bool TryOpen(InventoryScreenQuickAccessPanel panel, EBoundItem slot, Ammo ammo)
    {
        var owner = panel._playerOwner;
        if (owner == null || !owner.CanUseMeds())
        {
            return false;
        }

        if (panel.healingSelector.IsActive || panel.grenadeSelector.IsShown || panel.ammoSelector.IsShown)
        {
            return false;
        }

        var magazines = ChargeableMagazines.Find(owner.Player.InventoryController, ammo);
        if (magazines.Count == 0)
        {
            return false;
        }

        _ = SelectAndLoad(panel, slot, ammo, magazines);
        return true;
    }

    private static async Task SelectAndLoad(InventoryScreenQuickAccessPanel panel, EBoundItem slot, Ammo ammo, List<Magazine> magazines)
    {
        var player = panel._playerOwner.Player;
        var slotView = panel._boundItems[slot];
        var items = new Il2CppSystem.Collections.Generic.List<Item>();
        foreach (var magazine in magazines)
        {
            items.Add(magazine);
        }

        try
        {
            slotView.ShowArrow(true);
            panel.SetVisibility(true);
            slotView.SwitchVisualSelection(true);

            var selected = await panel
                .ammoSelector.ShowAcceptableMags(
                    items.Cast<Il2CppSystem.Collections.Generic.IEnumerable<Item>>(),
                    player.InventoryController,
                    slotView.transform.position,
                    panel._insurance
                )
                .AsManaged();

            var chosen = selected?.TryCast<Magazine>();
            if (chosen != null)
            {
                MagazineCharger.TryLoad(player, ammo, [chosen]);
            }
        }
        catch (Exception ex)
        {
            MagazineChargeFeature.Log.LogError(ex);
        }
        finally
        {
            panel.SetVisibility(false);
            slotView.ShowArrow(false);
            slotView.SwitchVisualSelection(false);
        }
    }
}
