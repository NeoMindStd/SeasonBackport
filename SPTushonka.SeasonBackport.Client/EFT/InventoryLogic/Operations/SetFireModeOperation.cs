using Comfort.Common;
using SPTushonka.GameClasses;

namespace EFT.InventoryLogic.Operations;

[GameClass]
public sealed partial class SetFireModeOperation : AbstractAsyncOperation<SetFireModeResult>
{
    public SetFireModeResult Result;

    public partial SetFireModeOperation(ushort id, ItemController controller, SetFireModeResult result);

    partial void OnCreated(ushort id, ItemController controller, SetFireModeResult result)
    {
        Result = result;
    }

    public override Il2CppSystem.Threading.Tasks.Task<IResult> ExecuteInternal()
    {
        return Il2CppSystem.Threading.Tasks.Task.FromResult(ExecuteAndFinish());
    }

    public override InventoryOperationDescriptor ToDescriptor()
    {
        return new SetFireModeOperationDescriptor
        {
            Operation = this,
            OwnerId = OwnerId,
            OperationId = Id,
            ItemId = Result.FireModeComponent.Item.Id,
            FireMode = Result.FireMode,
        };
    }

    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        var item = Result.FireModeComponent.Item;
        return new SetFireModeCommand
        {
            Item = item.Id,
            FireMode = Result.FireMode.ToString(),
            FromOwner = ConvertOwner(GetRealOwner(item.Parent, item.OriginalAddress), ownerId),
        };
    }
}
