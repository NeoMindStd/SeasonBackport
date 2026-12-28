using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ItemMoves;

public class ItemRotationPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Grid), nameof(Grid.FindFreeSpace));
    }

    [PatchPrefix]
    public static bool PatchPrefix(Grid __instance, Item __0, ref LocationInGrid __result)
    {
        var address = __0.CurrentAddress?.TryCast<GridItemAddress>();
        if (address == null || address.LocationInGrid.r != ItemRotation.Vertical)
        {
            return true;
        }

        var size = __0.CalculateCellSize();
        if (size.X == size.Y || !__instance.Filters.CheckItemFilter(__0))
        {
            return true;
        }

        var current = __instance.GetItemLocation(__0);
        if (current is null)
        {
            __result = FindTurnedFirst(__instance, size);
            return false;
        }

        __instance.RemoveItem(__0, current);
        try
        {
            __result = FindTurnedFirst(__instance, size);
        }
        finally
        {
            __instance.PlaceItem(__0, current);
        }

        return false;
    }

    private static LocationInGrid FindTurnedFirst(Grid grid, IntVec2 size)
    {
        return grid.FindFreeSpaceInGrid(size.Y, size.X, ItemRotation.Vertical)
            ?? grid.FindFreeSpaceInGrid(size.X, size.Y, ItemRotation.Horizontal);
    }
}
