using System;
using System.Collections.Generic;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;

namespace EFT.UI;

/// <summary>
///     Applies moves in memory so that the next one sees their result, and takes all of them back when disposed
/// </summary>
public sealed class MultiSelectSimulation(ItemController controller) : IDisposable
{
    private readonly List<IOperationResult> _applied = [];

    public bool TryApply(Item item, IOperationResult operation, out Error error)
    {
        error = null;
        if (operation is IPossibleDestroyResult destroy && destroy.ItemsDestroyRequired)
        {
            error = new DiscardLimitsReachedError(item, destroy.ItemsToDestroy);
            return false;
        }

        if (!controller.CanExecute(operation))
        {
            error = new NoPossibleActionsError(item);
            return false;
        }

        if (operation is not ISyncOperation syncOperation)
        {
            return true;
        }

        var result = syncOperation.Execute();
        if (result.Failed)
        {
            error = result.Error;
            return false;
        }

        _applied.Add(result.Value);
        return true;
    }

    public void Dispose()
    {
        for (var i = _applied.Count - 1; i >= 0; i--)
        {
            _applied[i].RollBack();
        }

        _applied.Clear();
    }
}
