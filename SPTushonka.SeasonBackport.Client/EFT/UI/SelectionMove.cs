using EFT.InventoryLogic;
using SPTushonka.SeasonBackport.MultiSelect;

namespace EFT.UI;

public sealed class SelectionMove(SelectedItem entry, IOperationResult operation)
{
    public SelectedItem Entry { get; } = entry;

    // Null when the container under the cursor has to accept the item itself
    public IOperationResult Operation { get; } = operation;
}
