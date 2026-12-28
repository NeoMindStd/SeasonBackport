using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class AmmoQuickSlotPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.SetQuickSlotItem));
    }

    [PatchPrefix]
    public static bool Prefix(Player __instance, EBoundItem quickSlot)
    {
        var inventory = __instance.InventoryController;
        var ammo = inventory.Inventory.FastAccess.GetBoundItem(quickSlot)?.TryCast<Ammo>();
        if (ammo == null)
        {
            return true;
        }

        if (!MagazineCharger.IsLoading(ammo))
        {
            var magazines = ChargeableMagazines.Find(inventory, ammo);
            ChargeableMagazines.SortByMissingRounds(inventory, magazines);
            MagazineCharger.TryLoad(__instance, ammo, magazines);
        }

        return false;
    }
}
