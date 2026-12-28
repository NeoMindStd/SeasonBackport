using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class AmmoIsBindablePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(InventoryController), nameof(InventoryController.IsAtBindablePlace));
    }

    [PatchPostfix]
    public static void Postfix(InventoryController __instance, Item item, ref bool __result)
    {
        if (!__result && item?.TryCast<Ammo>() != null)
        {
            __result = IsInFastAccessSlot(__instance.Inventory, item) && __instance.Examined(item);
        }
    }

    private static bool IsInFastAccessSlot(Inventory inventory, Item item)
    {
        var parentItem = item.CurrentAddress?.Container?.ParentItem;
        var parentSlot = parentItem?.CurrentAddress?.Container?.TryCast<Slot>();
        if (parentSlot == null)
        {
            return false;
        }

        foreach (var slotName in Inventory.FastAccessSlots)
        {
            if (inventory.Equipment.GetSlot(slotName).Pointer == parentSlot.Pointer)
            {
                return true;
            }
        }

        return false;
    }
}
