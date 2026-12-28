using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using SPTushonka.GameClasses;

namespace EFT;

[GameClass]
public sealed partial class SetSightModeOperationDescriptor : InventoryOperationDescriptor
{
    public string ItemId;
    public int ScopeIndex;
    public int Mode;

    public partial SetSightModeOperationDescriptor();

    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        var item = player.FindItemById(ItemId);
        if (item.Failed)
        {
            return item.Error;
        }

        var component = item.Value.GetItemComponent<SightComponent>();
        var result = component == null ? null : SetSightModeResult.Create(component, ScopeIndex, Mode);
        if (result == null || !result.IsAvailable)
        {
            return new StringError($"{this} is not available");
        }

        return new SetSightModeOperation(OperationId, player.InventoryController, result);
    }

    public override string ToString()
    {
        return $"{OperationId}: sight mode {ScopeIndex}.{Mode} of {ItemId}";
    }
}
