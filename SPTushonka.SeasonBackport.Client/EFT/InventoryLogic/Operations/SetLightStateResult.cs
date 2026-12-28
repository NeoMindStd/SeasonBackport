using Diz.LanguageExtensions;
using SPTushonka.GameClasses;
using SPTushonka.SeasonBackport.ItemModes;

namespace EFT.InventoryLogic.Operations;

[GameClass]
public sealed partial class SetLightStateResult : Il2CppSystem.Object, ISyncOperationResult
{
    public LightComponent LightComponent;
    public bool IsActive;
    public int SelectedMode;
    private bool _oldIsActive;
    private int _oldSelectedMode;

    public partial SetLightStateResult();

    public bool IsAvailable
    {
        get { return SelectedMode >= 0 && LightComponent.ClampSelectedMode(SelectedMode) == SelectedMode; }
    }

    public static SetLightStateResult Create(LightComponent component, bool isActive, int selectedMode)
    {
        return new SetLightStateResult
        {
            LightComponent = component,
            IsActive = isActive,
            SelectedMode = selectedMode,
            _oldIsActive = component.IsActive,
            _oldSelectedMode = component.SelectedMode,
        };
    }

    public bool CanExecute(ItemController itemController)
    {
        var item = LightComponent.Item;
        return IsAvailable
            && !ItemModeSwitcher.IsHeld(itemController, item)
            && ItemModeSwitcher.GetHeadLight(itemController, item) == null
            && !item.CheckAction(null).Failed;
    }

    public OperationResult Execute()
    {
        LightComponent.SetLightState(new LightsState(LightComponent.Item.Id, IsActive, SelectedMode));
        return (OperationResult<SetLightStateResult>)this;
    }

    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        if (status != CommandStatus.Succeed)
        {
            return;
        }

        LightComponent.Item.RaiseRefreshEvent(false, false);
        if (controller is Player.PlayerInventoryController inventory)
        {
            BodyLights.Refresh(inventory.Player, LightComponent.Item);
        }
    }

    public void RollBack()
    {
        LightComponent.SetLightState(new LightsState(LightComponent.Item.Id, _oldIsActive, _oldSelectedMode));
    }
}
