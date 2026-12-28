using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.InventoryLogic.Operations;
using SPTushonka.GameClasses;

namespace EFT;

[GameClass]
public sealed partial class SetFireModeOperationDescriptor : InventoryOperationDescriptor
{
    public string ItemId;
    public Weapon.EFireMode FireMode;

    public partial SetFireModeOperationDescriptor();

    public override OperationCreationResult<AbstractOperation> ToInventoryOperation(IPlayer player)
    {
        var item = player.FindItemById(ItemId);
        if (item.Failed)
        {
            return item.Error;
        }

        var component = item.Value.GetItemComponent<FireModeComponent>();
        var result = component == null ? null : SetFireModeResult.Create(component, FireMode);
        if (result == null || !result.IsAvailable)
        {
            return new StringError($"{this} is not available");
        }

        return new SetFireModeOperation(OperationId, player.InventoryController, result);
    }

    public override string ToString()
    {
        return $"{OperationId}: fire mode {FireMode} of {ItemId}";
    }
}
