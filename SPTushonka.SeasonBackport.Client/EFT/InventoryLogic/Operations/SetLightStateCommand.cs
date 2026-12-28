using SPTushonka.GameClasses;

namespace EFT.InventoryLogic.Operations;

[GameClass]
public sealed partial class SetLightStateCommand : CommandWithOwner
{
    [GameField]
    public partial string Action { get; set; }

    [GameField("item")]
    public partial string Item { get; set; }

    [GameField]
    public partial bool IsActive { get; set; }

    [GameField]
    public partial int SelectedMode { get; set; }

    public partial SetLightStateCommand();

    partial void OnCreated()
    {
        Action = "SetLightState";
    }
}
