using System;
using System.Globalization;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.ItemModes;
using UnityEngine;

namespace EFT.UI;

/// <summary>
///     Sub menu with the modes of a sight
/// </summary>
public sealed class SightModeContextInteractions : BaseEmptyContextInteractions
{
    public SightModeContextInteractions(IntPtr pointer)
        : base(pointer) { }

    public SightModeContextInteractions(Item item, ItemUiContext uiContext)
        : base(ClassInjector.DerivedConstructorPointer<SightModeContextInteractions>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<BaseEmptyContextInteractions>(this, uiContext);

        if (!HasSingleSelectableMode(item, out var sight))
        {
            return;
        }

        var modes = ItemModeTemplates.GetSightModes(sight.Item);
        var current = ESightModeType.None;
        foreach (var info in modes)
        {
            if (info.Scope == sight.SelectedScopeIndex && info.Mode == sight.SelectedScopeMode)
            {
                current = info.ModeType;
                break;
            }
        }

        foreach (var info in modes)
        {
            var zoom = sight.GetScopeModeZoom(info.Scope, info.Mode);
            var zoomText = zoom.ToString(CultureInfo.InvariantCulture);
            var caption = $"ESightModeType/{info.ModeType}";
            var isSelected = info.ModeType == current;
            if (sight.Item is SpecialScope)
            {
                caption = $"{caption.Localized()} x{zoomText}";
                isSelected = isSelected && Mathf.Approximately(sight.GetCurrentOpticZoom(), zoom);
            }

            Action click = () => SelectMode(sight, info.Scope, info.Mode);
            AddDynamicInteraction(
                $"{sight.Item.Id}_{info.Scope}_{info.Mode}_x{zoomText}",
                caption,
                click,
                isSelected ? ItemModeIcons.Selected : null
            );
        }
    }

    public override bool HasIcons
    {
        get { return true; }
    }

    public static bool HasAnySelectableMode(Item item, out SightComponent sight)
    {
        foreach (var component in item.GetItemComponentsInChildren<SightComponent>())
        {
            if (ItemModeTemplates.GetSightModes(component.Item).Length > 1)
            {
                sight = component;
                return true;
            }
        }

        sight = null;
        return false;
    }

    public static bool HasSingleSelectableMode(Item item, out SightComponent sight)
    {
        sight = null;
        foreach (var component in item.GetItemComponentsInChildren<SightComponent>())
        {
            if (ItemModeTemplates.GetSightModes(component.Item).Length <= 1)
            {
                continue;
            }

            if (sight != null)
            {
                return false;
            }

            sight = component;
        }

        return sight != null;
    }

    private void SelectMode(SightComponent sight, int scopeIndex, int mode)
    {
        RequestGlobalClose();
        ItemModeSwitcher.SetSightMode(UIContext._inventoryController, sight, scopeIndex, mode);
    }
}
