using Diz.LanguageExtensions;
using SPTushonka.GameClasses;
using SPTushonka.SeasonBackport.ItemModes;

namespace EFT.InventoryLogic.Operations;

[GameClass]
public sealed partial class SetFireModeResult : Il2CppSystem.Object, ISyncOperationResult
{
    public FireModeComponent FireModeComponent;
    public Weapon.EFireMode FireMode;
    private Weapon.EFireMode _oldFireMode;

    public partial SetFireModeResult();

    public bool IsAvailable
    {
        get
        {
            foreach (var available in FireModeComponent.AvailableEFireModes)
            {
                if (available == FireMode)
                {
                    return true;
                }
            }

            return false;
        }
    }

    public static SetFireModeResult Create(FireModeComponent component, Weapon.EFireMode fireMode)
    {
        return new SetFireModeResult
        {
            FireModeComponent = component,
            FireMode = fireMode,
            _oldFireMode = component.FireMode,
        };
    }

    public bool CanExecute(ItemController itemController)
    {
        var item = FireModeComponent.Item;
        return IsAvailable && !ItemModeSwitcher.IsHeld(itemController, item) && !item.CheckAction(null).Failed;
    }

    public OperationResult Execute()
    {
        FireModeComponent.SetFireMode(FireMode);
        return (OperationResult<SetFireModeResult>)this;
    }

    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        if (status == CommandStatus.Succeed)
        {
            FireModeComponent.Item.RaiseRefreshEvent(false, false);
        }
    }

    public void RollBack()
    {
        FireModeComponent.SetFireMode(_oldFireMode);
    }
}
