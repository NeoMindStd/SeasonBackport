using System;
using System.Reflection;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using Completion = EFT.InventoryLogic.Operations.AbstractOperation.__c__DisplayClass18_0;

namespace SPTushonka.SeasonBackport.ItemMoves;

public class ReserveCellsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(AbstractOperation), nameof(AbstractOperation.ExecuteWithoutDispose));
    }

    [PatchPrefix]
    public static void PatchPrefix(AbstractOperation __instance)
    {
        ReservedCells.Reserve(__instance);
    }

    [PatchFinalizer]
    public static void PatchFinalizer(AbstractOperation __instance, Exception __exception)
    {
        if (__exception != null)
        {
            ReservedCells.Release(__instance);
        }
    }
}

public class ReleaseCellsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Completion), nameof(Completion.Method_Internal_Void_IResult_PDM_0));
    }

    [PatchPrefix]
    public static void PatchPrefix(Completion __instance)
    {
        ReservedCells.Release(__instance.__4__this);
    }
}

public class ReservedCellsRaidEndPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.Dispose));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        ReservedCells.Clear();
    }
}

public class ReservedSpaceBufferPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Grid), nameof(Grid.FillSpaceBuffer));
    }

    [PatchPostfix]
    public static void PatchPostfix(Grid __instance)
    {
        if (!ReservedCells.IsEmpty)
        {
            ReservedCells.MarkTaken(__instance);
        }
    }
}

public class ReservedPlacePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Grid), nameof(Grid.AddInternal));
    }

    [PatchPrefix]
    public static bool PatchPrefix(Grid __instance, Item __0, LocationInGrid __1, bool __3, ref OperationResult<GridAddResult> __result)
    {
        if (
            __3
            || !ReservedCells.IsChecking
            || __1 is null
            || !ReservedCells.Contains(__instance, __1, __0.CalculateRotatedSize(__1.r))
            || !__instance.LiesWithinGrid(__0, __1)
        )
        {
            return true;
        }

        __result = new OperationResult<GridAddResult>(new Grid.PlaceTakenByAnotherItemError(__0, __1, __instance));
        return false;
    }
}

public class ReservedReplacementPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Grid), nameof(Grid.CanReplace));
    }

    [PatchPostfix]
    public static void PatchPostfix(Grid __instance, Item __0, Item __1, ref bool __result)
    {
        if (!__result || ReservedCells.IsEmpty)
        {
            return;
        }

        var location = __instance.GetItemLocation(__0);
        __result = !ReservedCells.Contains(__instance, location, __1.CalculateRotatedSize(location.r));
    }
}

public class ReservedResizePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Grid), nameof(Grid.Resize));
    }

    [PatchPrefix]
    public static bool PatchPrefix(Grid __instance, Item __0, IntVec2 __2, bool __3, ref OperationResult<IContainerResizeResult> __result)
    {
        if (!__3 || ReservedCells.IsEmpty)
        {
            return true;
        }

        var location = __instance.GetItemLocation(__0);
        if (location is null || !ReservedCells.Contains(__instance, location, location.r.Rotate(__2)))
        {
            return true;
        }

        __result = new OperationResult<IContainerResizeResult>(new Grid.WontFitToGridError(__0, location, __instance));
        return false;
    }
}

public class MoveCheckPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemManipulator), nameof(ItemManipulator.Move));
    }

    [PatchPrefix]
    public static void PatchPrefix(bool __3)
    {
        if (__3)
        {
            ReservedCells.BeginCheck();
        }
    }

    [PatchFinalizer]
    public static void PatchFinalizer(bool __3)
    {
        if (__3)
        {
            ReservedCells.EndCheck();
        }
    }
}

public class SwapCheckPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemManipulator), nameof(ItemManipulator.Swap));
    }

    [PatchPrefix]
    public static void PatchPrefix(bool __5)
    {
        if (__5)
        {
            ReservedCells.BeginCheck();
        }
    }

    [PatchFinalizer]
    public static void PatchFinalizer(bool __5)
    {
        if (__5)
        {
            ReservedCells.EndCheck();
        }
    }
}

public class SplitCheckPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemManipulator), nameof(ItemManipulator.SplitExact));
    }

    [PatchPrefix]
    public static void PatchPrefix(bool __5)
    {
        if (__5)
        {
            ReservedCells.BeginCheck();
        }
    }

    [PatchFinalizer]
    public static void PatchFinalizer(bool __5)
    {
        if (__5)
        {
            ReservedCells.EndCheck();
        }
    }
}
