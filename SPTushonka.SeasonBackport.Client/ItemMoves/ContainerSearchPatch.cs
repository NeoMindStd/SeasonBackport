using System.Reflection;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using Containers = Il2CppSystem.Collections.Generic.IEnumerable<EFT.InventoryLogic.IContainer>;
using QuickSearch = EFT.InventoryLogic.ItemManipulator.__c__DisplayClass27_0;

namespace SPTushonka.SeasonBackport.ItemMoves;

public class ContainerSearchPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(QuickSearch),
            nameof(QuickSearch.Method_Internal_OperationResult_1_IItemOperationResult_IEnumerable_1_IContainer_PDM_0)
        );
    }

    [PatchPrefix]
    public static bool PatchPrefix(QuickSearch __instance, Containers __0, ref OperationResult<IItemOperationResult> __result)
    {
        // Bots also search a place for loot that someone else took in the meantime
        if (__instance.item.CurrentAddress == null)
        {
            __result = new OperationResult<IItemOperationResult>(__instance.noActionsError);
            return false;
        }

        __result = Search(__instance, __0);
        return false;
    }

    private static OperationResult<IItemOperationResult> Search(QuickSearch search, Containers containers)
    {
        var item = search.item;
        var ordered = GridOrder.SmallFirst(containers);
        var list = new Il2CppSystem.Collections.Generic.List<IContainer>(ordered.Count);
        foreach (var container in ordered)
        {
            list.Add(container);
        }

        var error = ordered.Count == 0 ? search.noActionsError : search.noSpaceError;
        var stacks = list.Cast<Containers>();
        if ((search.order & ItemManipulator.EMoveItemOrder.TryTransfer) == ItemManipulator.EMoveItemOrder.TryTransfer)
        {
            if (ItemManipulator.TryFindMergeableItem(stacks, item, out var target, 1))
            {
                var transfer = ItemManipulator.TransferOrMerge(item, target, search.controller, search.simulate);
                if (transfer.Succeeded)
                {
                    return new OperationResult<IItemOperationResult>(transfer.Value.Cast<IItemOperationResult>());
                }

                error = transfer.Error;
            }
        }
        else if ((search.order & ItemManipulator.EMoveItemOrder.TryMerge) != 0)
        {
            if (ItemManipulator.TryFindMergeableItem(stacks, item, out var target))
            {
                var merge = ItemManipulator.Merge(item, target, search.controller, search.simulate);
                if (merge.Succeeded)
                {
                    return new OperationResult<IItemOperationResult>(merge.Value.Cast<IItemOperationResult>());
                }

                error = merge.Error;
            }
        }

        foreach (var container in ordered)
        {
            if (
                !container.TryFindLocationForItem(item, out var location)
                || location.Equals(item.CurrentAddress)
                || location.IsChildOf(item)
            )
            {
                continue;
            }

            var move = ItemManipulator.Move(item, location, search.controller, search.simulate);
            if (move.Failed)
            {
                error = move.Error;
                continue;
            }

            if (!move.Value.ItemsDestroyRequired)
            {
                return new OperationResult<IItemOperationResult>(move.Value.Cast<IItemOperationResult>());
            }

            error = new DiscardLimitsReachedError(item, move.Value.ItemsToDestroy);
        }

        return new OperationResult<IItemOperationResult>(error);
    }
}
