using Comfort.Common;
using SPTushonka.GameClasses;

namespace EFT.InventoryLogic.Operations;

[GameClass]
public sealed partial class SetSightModeOperation : AbstractAsyncOperation<SetSightModeResult>
{
    public SetSightModeResult Result;

    public partial SetSightModeOperation(ushort id, ItemController controller, SetSightModeResult result);

    partial void OnCreated(ushort id, ItemController controller, SetSightModeResult result)
    {
        Result = result;
    }

    public override Il2CppSystem.Threading.Tasks.Task<IResult> ExecuteInternal()
    {
        return Il2CppSystem.Threading.Tasks.Task.FromResult(ExecuteAndFinish());
    }

    public override InventoryOperationDescriptor ToDescriptor()
    {
        return new SetSightModeOperationDescriptor
        {
            Operation = this,
            OwnerId = OwnerId,
            OperationId = Id,
            ItemId = Result.SightComponent.Item.Id,
            ScopeIndex = Result.ScopeIndex,
            Mode = Result.Mode,
        };
    }

    public override BaseInventoryCommand ToBaseInventoryCommand(string ownerId)
    {
        var item = Result.SightComponent.Item;
        return new SetSightModeCommand
        {
            Item = item.Id,
            ScopeIndex = Result.ScopeIndex,
            Mode = Result.Mode,
            FromOwner = ConvertOwner(GetRealOwner(item.Parent, item.OriginalAddress), ownerId),
        };
    }
}
