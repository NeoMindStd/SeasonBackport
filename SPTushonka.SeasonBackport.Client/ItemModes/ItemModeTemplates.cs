using EFT.InventoryLogic;
using SPTushonka.SeasonBackport.Json;

namespace SPTushonka.SeasonBackport.ItemModes;

/// <summary>
///     Modes that the server lists for sights and tactical devices
/// </summary>
public static class ItemModeTemplates
{
    private const string LightModesField = "LightModesInfo";
    private const string SightModesField = "SightModeTypeInfo";

    internal static void Watch()
    {
        ExtraFields.Watch<TacticalComboTemplate>(LightModesField);
        ExtraFields.Watch<FlashlightTemplate>(LightModesField);
        ExtraFields.Watch<SightModTemplate>(SightModesField);
    }

    public static LightModeInfo[] GetLightModes(Item item)
    {
        return ExtraFields.Read<LightModeInfo[]>(item.Template, LightModesField) ?? [];
    }

    public static SightModeTypeInfo[] GetSightModes(Item item)
    {
        return ExtraFields.Read<SightModeTypeInfo[]>(item.Template, SightModesField) ?? [];
    }
}
