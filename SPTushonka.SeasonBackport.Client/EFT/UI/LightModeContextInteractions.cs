using System;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.ItemModes;

namespace EFT.UI;

/// <summary>
///     Sub menu with the light modes of a tactical device
/// </summary>
public sealed class LightModeContextInteractions : BaseLightModeContextInteractions
{
    public LightModeContextInteractions(IntPtr pointer)
        : base(pointer) { }

    public LightModeContextInteractions(Item item, ItemUiContext uiContext)
        : base(ClassInjector.DerivedConstructorPointer<LightModeContextInteractions>(), uiContext, item, ModeSelector) { }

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
        light.GetModes(light.SelectedMode, out _, out var laserMode);
        ApplyModes(light, mode, laserMode, false);
    }

    private static ELightMode ModeSelector(LightModeInfo info)
    {
        return info.Light;
    }
}
