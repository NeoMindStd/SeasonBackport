using System;
using System.Collections.Generic;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.ItemModes;

namespace EFT.UI;

/// <summary>
///     Sub menu with the modes of one half of a tactical device
/// </summary>
public abstract class BaseLightModeContextInteractions : BaseEmptyContextInteractions
{
    protected BaseLightModeContextInteractions(IntPtr pointer)
        : base(pointer) { }

    protected BaseLightModeContextInteractions(
        IntPtr pointer,
        ItemUiContext uiContext,
        Item item,
        Func<LightModeInfo, ELightMode> modeSelector
    )
        : base(pointer)
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<BaseEmptyContextInteractions>(this, uiContext);

        if (!HasSingleSelectableMode(item, modeSelector, out var light))
        {
            return;
        }

        var current = ELightMode.Off;
        SortedSet<ELightMode> modes = [ELightMode.Off];
        foreach (var info in ItemModeTemplates.GetLightModes(light.Item))
        {
            modes.Add(modeSelector(info));
            if (light.IsActive && info.ModeIndex == light.SelectedMode)
            {
                current = modeSelector(info);
            }
        }

        foreach (var mode in modes)
        {
            var sameMode = mode == current;
            Action click = () =>
            {
                if (!sameMode)
                {
                    SelectMode(light, mode);
                }
            };
            AddDynamicInteraction($"{light.Item.Id}_{mode}", $"ELightMode/{mode}", click, sameMode ? ItemModeIcons.Selected : null);
        }
    }

    public override bool HasIcons
    {
        get { return true; }
    }

    [HideFromIl2Cpp]
    protected static bool HasAnySelectableMode(Item item, Func<LightModeInfo, ELightMode> modeSelector, out LightComponent light)
    {
        foreach (var component in item.GetItemComponentsInChildren<LightComponent>())
        {
            if (HasMode(component, modeSelector))
            {
                light = component;
                return true;
            }
        }

        light = null;
        return false;
    }

    [HideFromIl2Cpp]
    protected static bool HasSingleSelectableMode(Item item, Func<LightModeInfo, ELightMode> modeSelector, out LightComponent light)
    {
        light = null;
        foreach (var component in item.GetItemComponentsInChildren<LightComponent>())
        {
            if (!HasMode(component, modeSelector))
            {
                continue;
            }

            if (light != null)
            {
                return false;
            }

            light = component;
        }

        return light != null;
    }

    [HideFromIl2Cpp]
    protected abstract void SelectMode(LightComponent light, ELightMode mode);

    [HideFromIl2Cpp]
    protected void ApplyModes(LightComponent light, ELightMode lightMode, ELightMode laserMode, bool prioritizeLaser)
    {
        RequestGlobalClose();
        var state = light.CreateLightsState(lightMode, laserMode, prioritizeLaser);
        ItemModeSwitcher.SetLightState(UIContext._inventoryController, light, state);
    }

    private static bool HasMode(LightComponent light, Func<LightModeInfo, ELightMode> modeSelector)
    {
        foreach (var info in ItemModeTemplates.GetLightModes(light.Item))
        {
            if (modeSelector(info) != ELightMode.Off)
            {
                return true;
            }
        }

        return false;
    }
}
