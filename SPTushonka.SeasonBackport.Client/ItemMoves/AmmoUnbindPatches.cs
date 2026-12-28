using System;
using System.Collections.Generic;
using System.Reflection;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnbindResults = Il2CppSystem.Collections.Generic.List<EFT.InventoryLogic.UnbindResult>;

namespace SPTushonka.SeasonBackport.ItemMoves;

public class AmmoMoveUnbindPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemManipulator), nameof(ItemManipulator.Move));
    }

    [PatchPostfix]
    public static void PatchPostfix(Item __0, bool __3, OperationResult<MoveResult> __result)
    {
        if (__3 || __result.Failed || __0.TryCast<Ammo>() == null)
        {
            return;
        }

        var move = __result.Value;
        var owner = move.From.GetOwner()?.TryCast<ItemController>();
        var unbinds = move._unbindResults;
        ItemManipulator.TryUnbindItems(owner, __0, ref unbinds, false);
        UnbindBrokenWeapon(owner, move.From, unbinds);
        UnbindBrokenWeapon(owner, move.To, unbinds);
    }

    private static void UnbindBrokenWeapon(ItemController owner, ItemAddress address, UnbindResults unbinds)
    {
        var root = address.Container.ParentItem.GetRootItem().TryCast<CompoundItem>();
        if (root != null && new Il2CppSystem.Collections.Generic.List<Slot>(root.MissingVitalParts).Count > 0)
        {
            ItemManipulator.TryUnbindItems(owner, root, ref unbinds, false);
        }
    }
}

public class AmmoMergeUnbindPatch : ModulePatch
{
    private static readonly Dictionary<IntPtr, MergeUnbinds> Merges = [];

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemManipulator), nameof(ItemManipulator.Merge));
    }

    [PatchPostfix]
    public static void PatchPostfix(Item __0, bool __3, OperationResult<MergeResult> __result)
    {
        if (__3 || __result.Failed)
        {
            return;
        }

        var merge = __result.Value;
        var unbinds = new UnbindResults();
        ItemManipulator.TryUnbindItems(merge.From.GetOwner()?.TryCast<ItemController>(), __0, ref unbinds, false);
        if (unbinds.Count > 0)
        {
            Merges[merge.Pointer] = new MergeUnbinds(merge, unbinds);
        }
    }

    internal static UnbindResults Take(MergeResult merge)
    {
        return Merges.Remove(merge.Pointer, out var unbinds) ? unbinds.Results : null;
    }

    private sealed record MergeUnbinds(MergeResult Merge, UnbindResults Results);
}

public class MergeRollBackPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MergeResult), nameof(MergeResult.RollBack));
    }

    [PatchPostfix]
    public static void PatchPostfix(MergeResult __instance)
    {
        var unbinds = AmmoMergeUnbindPatch.Take(__instance);
        for (var i = 0; i < (unbinds?.Count ?? 0); i++)
        {
            unbinds[i].RollBack();
        }
    }
}

public class MergeEventsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MergeResult), nameof(MergeResult.RaiseEvents));
    }

    [PatchPrefix]
    public static void PatchPrefix(MergeResult __instance, IItemOwner __0, CommandStatus __1)
    {
        if (__1 == CommandStatus.Begin)
        {
            return;
        }

        var unbinds = AmmoMergeUnbindPatch.Take(__instance);
        for (var i = 0; i < (unbinds?.Count ?? 0); i++)
        {
            unbinds[i].RaiseEvents(__0, __1);
        }
    }
}
