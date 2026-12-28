using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using SPTushonka.GameClasses;

namespace EFT;

[GameClass]
public sealed partial class SetLightStateOperationDescriptor : InventoryOperationDescriptor
{
    public string ItemId;
    public bool IsActive;
    public int SelectedMode;

    public partial SetLightStateOperationDescriptor();

    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        var item = player.FindItemById(ItemId);
        if (item.Failed)
        {
            return item.Error;
        }

        var component = item.Value.GetItemComponent<LightComponent>();
        var result = component == null ? null : SetLightStateResult.Create(component, IsActive, SelectedMode);
        if (result == null || !result.IsAvailable)
        {
            return new StringError($"{this} is not available");
        }

        return new SetLightStateOperation(OperationId, player.InventoryController, result);
    }

    public override string ToString()
    {
        return $"{OperationId}: light mode {SelectedMode} of {ItemId}, on {IsActive}";
    }
}
