using System;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.ItemModes;

namespace EFT.UI;

/// <summary>
///     Sub menu with the laser modes of a tactical device
/// </summary>
public sealed class LaserModeContextInteractions : BaseLightModeContextInteractions
{
    public LaserModeContextInteractions(IntPtr pointer)
        : base(pointer) { }

    public LaserModeContextInteractions(Item item, ItemUiContext uiContext)
        : base(ClassInjector.DerivedConstructorPointer<LaserModeContextInteractions>(), uiContext, item, ModeSelector) { }

    public static bool HasAnySelectableMode(Item item, out LightComponent light)
    {
        return HasAnySelectableMode(item, ModeSelector, out light);
    }

    public static bool HasSingleSelectableMode(Item item, out LightComponent light)
    {
        return HasSingleSelectableMode(item, ModeSelector, out light);
    }

    [HideFromIl2Cpp]
    protected override void SelectMode(LightComponent light, ELightMode mode)
    {
        light.GetModes(light.SelectedMode, out var lightMode, out _);
        ApplyModes(light, lightMode, mode, true);
    }

    private static ELightMode ModeSelector(LightModeInfo info)
    {
        return info.Laser;
    }
}
