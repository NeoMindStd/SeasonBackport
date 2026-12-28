using SPTushonka.GameClasses;

namespace EFT.InventoryLogic.Operations;

[GameClass]
public sealed partial class SetSightModeCommand : CommandWithOwner
{
    [GameField]
    public partial string Action { get; set; }

    [GameField("item")]
    public partial string Item { get; set; }

    [GameField]
    public partial int ScopeIndex { get; set; }

    [GameField]
    public partial int Mode { get; set; }

    public partial SetSightModeCommand();

    partial void OnCreated()
    {
        Action = "SetSightMode";
    }
}
