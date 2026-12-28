using System;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.ItemModes;

namespace EFT.UI;

/// <summary>
///     Sub menu with the fire modes of a weapon
/// </summary>
public sealed class FireModeContextInteractions : BaseEmptyContextInteractions
{
    public FireModeContextInteractions(IntPtr pointer)
        : base(pointer) { }

    public FireModeContextInteractions(Item item, ItemUiContext uiContext)
        : base(ClassInjector.DerivedConstructorPointer<FireModeContextInteractions>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<BaseEmptyContextInteractions>(this, uiContext);

        var component = item.GetItemComponent<FireModeComponent>();
        if (component == null)
        {
            return;
        }

        foreach (var mode in component.AvailableEFireModes)
        {
            var isSelected = component.FireMode == mode;
            Action click = () =>
            {
                if (!isSelected)
                {
                    SelectFireMode(component, mode);
                }
            };
            AddDynamicInteraction($"{item.Id}_{mode}", mode.ToString().Localized(), click, isSelected ? ItemModeIcons.Selected : null);
        }
    }

    public override bool HasIcons
    {
        get { return true; }
    }

    public static bool CanChangeFireMode(Item item)
    {
        var component = item.GetItemComponent<FireModeComponent>();
        return component != null && component.AvailableEFireModes.Length > 1;
    }

    private void SelectFireMode(FireModeComponent component, Weapon.EFireMode mode)
    {
        RequestGlobalClose();
        ItemModeSwitcher.SetFireMode(UIContext._inventoryController, component, mode);
    }
}
