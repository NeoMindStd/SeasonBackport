using Comfort.Common;
using SPTushonka.GameClasses;

namespace EFT.InventoryLogic.Operations;

[GameClass]
public sealed partial class SetLightStateOperation : AbstractAsyncOperation<SetLightStateResult>
{
    public SetLightStateResult Result;

    public partial SetLightStateOperation(ushort id, ItemController controller, SetLightStateResult result);

    partial void OnCreated(ushort id, ItemController controller, SetLightStateResult result)
    {
        Result = result;
    }

    public override Il2CppSystem.Threading.Tasks.Task<IResult> ExecuteInternal()
    {
        return Il2CppSystem.Threading.Tasks.Task.FromResult(ExecuteAndFinish());
    }

    public override InventoryOperationDescriptor ToDescriptor()
    {
        return new SetLightStateOperationDescriptor
        {
            Operation = this,
            OwnerId = OwnerId,
            OperationId = Id,
            ItemId = Result.LightComponent.Item.Id,
            IsActive = Result.IsActive,
            SelectedMode = Result.SelectedMode,
        };
    }

    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        var item = Result.LightComponent.Item;
        return new SetLightStateCommand
        {
            Item = item.Id,
            IsActive = Result.IsActive,
            SelectedMode = Result.SelectedMode,
            FromOwner = ConvertOwner(GetRealOwner(item.Parent, item.OriginalAddress), ownerId),
        };
    }
}
