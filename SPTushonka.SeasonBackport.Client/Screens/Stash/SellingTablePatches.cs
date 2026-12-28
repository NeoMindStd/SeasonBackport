using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using EFT.Trading;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Stash;

internal static class SellingTable
{
    private const int Rows = 11;

    public static void Shrink(Assortment assortment)
    {
        var grid = assortment.SellingTableGrid;
        var height = grid.GridHeight;
        grid.ClampSize(grid.GridWidth, Rows, false);
        if (grid.GridHeight != height)
        {
            grid.RevalidateSpaceBuffer();
            grid.OnResizeField?.Invoke(grid.GridWidth, grid.GridHeight);
        }
    }
}

public class SellingTableGrowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Constructor(
            typeof(Assortment),
            [typeof(Trader), typeof(ITradingSession), typeof(ItemController), typeof(TraderAssortment), typeof(string), typeof(string)]
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(Assortment __instance)
    {
        __instance.SellingTableGrid._CanStretchVertically_k__BackingField = true;
    }
}

public class UnprepareSellItemPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Assortment), nameof(Assortment.UnprepareSellItem));
    }

    [PatchPostfix]
    public static void PatchPostfix(Assortment __instance)
    {
        SellingTable.Shrink(__instance);
    }
}

public class ClearSellItemsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Assortment), nameof(Assortment.ClearSellItems));
    }

    [PatchPostfix]
    public static void PatchPostfix(Assortment __instance)
    {
        SellingTable.Shrink(__instance);
    }
}
