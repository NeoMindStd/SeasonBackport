using SPTushonka.GameClasses;

namespace EFT.InventoryLogic.Operations;

[GameClass]
public sealed partial class SetFireModeCommand : CommandWithOwner
{
    [GameField]
    public partial string Action { get; set; }

    [GameField("item")]
    public partial string Item { get; set; }

    [GameField]
    public partial string FireMode { get; set; }

    public partial SetFireModeCommand();

    partial void OnCreated()
    {
        Action = "SetFireMode";
    }
}
