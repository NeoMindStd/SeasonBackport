using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.ItemMenu;
using UnityEngine;

namespace EFT.UI;

/// <summary>
///     Sub menu with the points of one GPS category
/// </summary>
public sealed class GpsContextInteractions : BaseEmptyContextInteractions
{
    private const string METERS = "UI/Gps/Meter";

    public GpsContextInteractions(IntPtr pointer)
        : base(pointer) { }

    public GpsContextInteractions(IGpsPointProvider pointProvider, ItemUiContext uiContext)
        : base(ClassInjector.DerivedConstructorPointer<GpsContextInteractions>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<BaseEmptyContextInteractions>(this, uiContext);

        foreach (var point in pointProvider.GetPoints())
        {
            var interaction = CreateGpsDynamicContextInteraction(point);
            _dynamicInteractions[interaction.Key] = interaction;
        }
    }

    public override bool HasIcons
    {
        get { return false; }
    }

    [HideFromIl2Cpp]
    private static DynamicContextInteraction CreateGpsDynamicContextInteraction(IGpsPointData point)
    {
        var interaction = new DynamicContextInteraction(point.Id, point.Name, (Action)point.SelectAction, null, null, null);
        var description = string.IsNullOrEmpty(point.Description) ? string.Empty : $"{point.Description.Localized()}\n";
        var distance = Mathf.RoundToInt(point.DistanceVector.magnitude);
        interaction.SetTooltip($"{description} {distance}{METERS.Localized()}");
        return interaction;
    }
}
