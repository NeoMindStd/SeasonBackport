using System.Reflection;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.MultiSelect;

namespace SPTushonka.SeasonBackport.ItemMoves;

public class QuickMoveContextPatch : ModulePatch
{
    public static bool IsSearching { get; private set; }
    public static bool IsWindowTarget { get; private set; }

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.QuickFindAppropriatePlace));
    }

    [PatchPrefix]
    public static void PatchPrefix(ItemUiContext __instance, ItemContext itemContext)
    {
        IsSearching = true;
        var window = __instance._currentPriorityCompoundItem;
        IsWindowTarget = window != null && !itemContext.Item.IsChildOf(window);
    }

    [PatchFinalizer]
    public static void PatchFinalizer()
    {
        IsSearching = false;
    }
}

public class QuickMoveErrorPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemManipulator), nameof(ItemManipulator.QuickFindAppropriatePlace));
    }

    // A full window refuses the item. Without the flag it moves to another place of its own container
    [PatchPrefix]
    public static void PatchPrefix(ref ItemManipulator.EMoveItemOrder order)
    {
        if (QuickMoveContextPatch.IsSearching && QuickMoveContextPatch.IsWindowTarget)
        {
            order |= ItemManipulator.EMoveItemOrder.IgnoreItemParent;
        }
    }

    [PatchPostfix]
    public static void PatchPostfix(IEnumerable<CompoundItem> __2, ref OperationResult<IItemOperationResult> __result)
    {
        if (!QuickMoveContextPatch.IsSearching || !__result.Failed)
        {
            return;
        }

        var error = __result.Error;
        if (error.TryCast<UnknownAddressError>() != null)
        {
            __result = new OperationResult<IItemOperationResult>(QuickMove.Explain(error, null));
            return;
        }

        var targets = new List<CompoundItem>(__2);
        if (targets.Count == 1 && error.TryCast<NoFreeSpaceError>() != null)
        {
            __result = new OperationResult<IItemOperationResult>(QuickMove.Explain(error, targets[0]));
        }
    }
}
