using System.Collections.Generic;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI;

namespace SPTushonka.SeasonBackport.MultiSelect;

public sealed class QuickPlan
{
    public List<SelectionMove> Moves { get; } = [];

    public List<string> Destinations { get; } = [];

    public int ItemCount { get; private set; }

    public Error Error { get; private set; }

    public void Add(SelectedItem entry, IOperationResult operation)
    {
        if (Moves.Count == 0 || Moves[^1].Entry != entry)
        {
            ItemCount++;
        }

        Moves.Add(new SelectionMove(entry, operation));
        var name = PlaceNames.Get(operation);
        if (!string.IsNullOrEmpty(name) && !Destinations.Contains(name))
        {
            Destinations.Add(name);
        }
    }

    public void SetError(Error error)
    {
        if (error is not ItemManipulator.ItemAlreadyThereError)
        {
            Error ??= error;
        }
    }
}
