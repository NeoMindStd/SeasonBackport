using EFT.InventoryLogic;
using EFT.UI;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class OperationSounds
{
    private const string Group = "generic";

    public static void PlayPickup()
    {
        Play(EInventorySoundType.pickup);
    }

    public static void PlayPlaced(IOperationResult operation)
    {
        Play(GetTargetParent(operation) is InventoryEquipment or Magazine ? EInventorySoundType.use : EInventorySoundType.drop);
    }

    private static void Play(EInventorySoundType type)
    {
        if (GUISounds.Exist(out var sounds))
        {
            sounds.PlayItemSound(Group, type);
        }
    }

    private static Item GetTargetParent(IOperationResult operation)
    {
        var address = operation switch
        {
            MoveResult move => move.To,
            SplitResult split => split.To,
            MergeResult merge => merge.TargetItem.CurrentAddress,
            TransferResult transfer => transfer.TargetItem.CurrentAddress,
            _ => null,
        };
        return address switch
        {
            SlotItemAddress slot => slot.Slot.ParentItem,
            StackSlotItemAddress stackSlot => stackSlot.StackSlot.ParentItem,
            _ => null,
        };
    }
}
