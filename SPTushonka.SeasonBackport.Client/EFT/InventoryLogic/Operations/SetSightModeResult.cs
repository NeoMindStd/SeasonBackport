using Diz.LanguageExtensions;
using SPTushonka.GameClasses;
using SPTushonka.SeasonBackport.ItemModes;

namespace EFT.InventoryLogic.Operations;

[GameClass]
public sealed partial class SetSightModeResult : Il2CppSystem.Object, ISyncOperationResult
{
    public SightComponent SightComponent;
    public int ScopeIndex;
    public int Mode;
    private int _oldSelectedScope;
    private int _oldMode;

    public partial SetSightModeResult();

    public bool IsAvailable
    {
        get
        {
            return ScopeIndex >= 0
                && ScopeIndex < SightComponent.ScopesCount
                && Mode >= 0
                && Mode < SightComponent.GetScopeModesCount(ScopeIndex);
        }
    }

    public static SetSightModeResult Create(SightComponent component, int scopeIndex, int mode)
    {
        return new SetSightModeResult
        {
            SightComponent = component,
            ScopeIndex = scopeIndex,
            Mode = mode,
            _oldSelectedScope = component.SelectedScopeIndex,
            _oldMode = scopeIndex >= 0 && scopeIndex < component.ScopesCount ? component.ScopesSelectedModes[scopeIndex] : 0,
        };
    }

    public bool CanExecute(ItemController itemController)
    {
        var item = SightComponent.Item;
        return IsAvailable && !ItemModeSwitcher.IsHeld(itemController, item) && !item.CheckAction(null).Failed;
    }

    public OperationResult Execute()
    {
        SightComponent.SelectedScopeIndex = ScopeIndex;
        SightComponent.SetScopeMode(ScopeIndex, Mode);
        return (OperationResult<SetSightModeResult>)this;
    }

    public void RaiseEvents(IItemOwner controller, CommandStatus status)
    {
        if (status == CommandStatus.Succeed)
        {
            SightComponent.Item.RaiseRefreshEvent(false, false);
        }
    }

    public void RollBack()
    {
        SightComponent.SetScopeMode(ScopeIndex, _oldMode);
        SightComponent.SelectedScopeIndex = _oldSelectedScope;
    }
}
