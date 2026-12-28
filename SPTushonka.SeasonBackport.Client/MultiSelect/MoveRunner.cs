using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI;
using SPTushonka.Reflection.Il2Cpp;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class MoveRunner
{
    private static readonly HashSet<IntPtr> _locked = [];

    /// <summary>
    ///     Whether a group still moves after a Ctrl or Alt click
    /// </summary>
    public static bool IsRunning { get; private set; }

    /// <summary>
    ///     Whether the views have to skip their own sound because a group is being dropped
    /// </summary>
    public static bool IsDropping { get; private set; }

    public static bool IsLocked(Item item)
    {
        return _locked.Count > 0 && _locked.Contains(item.Pointer);
    }

    public static void Move(ItemController controller, QuickPlan plan, Error fallback)
    {
        _ = RunQuickAsync(controller, plan, fallback, _ => OperationSounds.PlayPickup());
    }

    public static void Equip(ItemController controller, QuickPlan plan, Error fallback)
    {
        _ = RunQuickAsync(controller, plan, fallback, OperationSounds.PlayPlaced);
    }

    public static void Drop(MultiSelectPlacement plan, DragItemContext leader)
    {
        _ = DropAsync(plan, leader);
    }

    private static async Task RunQuickAsync(ItemController controller, QuickPlan plan, Error fallback, Action<IOperationResult> playSound)
    {
        IsRunning = true;
        var revision = MultiSelectSelection.Revision;
        var done = await RunAsync(controller, plan.Moves, plan.Error, fallback, playSound);
        IsRunning = false;
        if (done > 0 && revision == MultiSelectSelection.Revision)
        {
            MultiSelectSelection.Clear();
        }
    }

    private static async Task DropAsync(MultiSelectPlacement plan, DragItemContext leader)
    {
        List<SelectedItem> selected = [.. MultiSelectSelection.Items];
        List<DragItemContext> contexts = [];
        foreach (var move in plan.Moves)
        {
            contexts.Add(move.Operation == null ? move.Entry.CreateDragContext(leader) : null);
        }

        var locked = Lock(selected);
        await RunAsync(plan.Target.Controller, plan.Moves, plan.Error, null, OperationSounds.PlayPlaced, plan.Target, contexts);
        Unlock(locked);
        foreach (var context in contexts)
        {
            context?.Dispose();
        }

        foreach (var entry in selected)
        {
            MultiSelectSelection.Deselect(entry.Item);
        }
    }

    private static List<IntPtr> Lock(List<SelectedItem> entries)
    {
        List<IntPtr> locked = [];
        foreach (var entry in entries)
        {
            if (_locked.Add(entry.Item.Pointer))
            {
                locked.Add(entry.Item.Pointer);
            }
        }

        return locked;
    }

    private static void Unlock(List<IntPtr> locked)
    {
        foreach (var pointer in locked)
        {
            _locked.Remove(pointer);
        }
    }

    private static async Task<int> RunAsync(
        ItemController controller,
        List<SelectionMove> moves,
        Error planError,
        Error fallback,
        Action<IOperationResult> playSound,
        DropTarget target = null,
        List<DragItemContext> contexts = null
    )
    {
        var done = 0;
        try
        {
            MultiSelectErrors.Show(planError ?? (moves.Count == 0 ? fallback : null));
            Error error = null;
            var stopped = false;
            var screenController = ItemUiContext.Instance._itemController;
            for (var i = 0; i < moves.Count && !stopped && IsCurrent(screenController); i++)
            {
                var operation = moves[i].Operation;
                if (operation != null)
                {
                    var failure = await ExecuteAsync(controller, operation, fallback ?? new NoPossibleActionsError(moves[i].Entry.Item));
                    error ??= failure;
                    stopped = failure != null;
                }
                else if (!target.CanAccept(contexts[i], out var result))
                {
                    error ??= result?.Error;
                    continue;
                }
                else
                {
                    operation = result.Value;
                    IsDropping = true;
                    await target.AcceptAsync(contexts[i]);
                    IsDropping = false;
                }

                if (!stopped)
                {
                    done++;
                    playSound?.Invoke(operation);
                    playSound = null;
                }
            }

            MultiSelectErrors.Show(error);
        }
        catch (Exception exception)
        {
            MultiSelectFeature.Log.LogError(exception);
        }
        finally
        {
            IsDropping = false;
        }

        return done;
    }

    private static async Task<Error> ExecuteAsync(ItemController controller, IOperationResult operation, Error refusal)
    {
        if (!controller.CanExecute(operation))
        {
            return refusal;
        }

        var result = await controller.TryRunNetworkTransaction(new OperationResult(operation)).AsManaged();
        return result.Succeed ? null : new StringError(result.Error ?? string.Empty);
    }

    // The player can open another inventory while the server still answers
    private static bool IsCurrent(ItemController screenController)
    {
        var uiContext = ItemUiContext.Instance;
        return uiContext != null && screenController.IsSame(uiContext._itemController);
    }
}
