using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ItemMoves;

public class SortingTablePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(InventoryController), nameof(InventoryController.IsRootAddressIsStash));
    }

    [PatchPostfix]
    public static void PatchPostfix(InventoryController __instance, ItemAddress __0, ref bool __result)
    {
        __result = __result || __0.IsChildOf(__instance.Inventory.SortingTable);
    }
}
