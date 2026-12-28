using EFT;
using EFT.InventoryLogic;

namespace SPTushonka.SeasonBackport.ItemModes;

public static class LightComponentExtensions
{
    /// <summary>
    ///     Finds both halves of a mode. They are off when the device is off.
    /// </summary>
    /// <param name="component">Light of the device</param>
    /// <param name="modeIndex">Index of the mode</param>
    /// <param name="light">Mode of the light half</param>
    /// <param name="laser">Mode of the laser half</param>
    public static void GetModes(this LightComponent component, int modeIndex, out ELightMode light, out ELightMode laser)
    {
        light = ELightMode.Off;
        laser = ELightMode.Off;
        if (!component.IsActive)
        {
            return;
        }

        foreach (var info in ItemModeTemplates.GetLightModes(component.Item))
        {
            if (info.ModeIndex == modeIndex)
            {
                light = info.Light;
                laser = info.Laser;
                return;
            }
        }
    }

    /// <summary>
    ///     State with both halves, or with the prioritized half when no mode has both
    /// </summary>
    /// <param name="component">Light of the device</param>
    /// <param name="light">Mode of the light half</param>
    /// <param name="laser">Mode of the laser half</param>
    /// <param name="prioritizeLaser">Whether the laser half is the prioritized one</param>
    /// <returns>State for the game's light change</returns>
    public static LightsState CreateLightsState(this LightComponent component, ELightMode light, ELightMode laser, bool prioritizeLaser)
    {
        var id = component.Item.Id;
        if (light == ELightMode.Off && laser == ELightMode.Off)
        {
            return new LightsState(id, false, component.SelectedMode);
        }

        LightModeInfo fallback = null;
        foreach (var info in ItemModeTemplates.GetLightModes(component.Item))
        {
            if (info.Light == light && info.Laser == laser)
            {
                return new LightsState(id, true, info.ModeIndex);
            }

            if (prioritizeLaser ? info.Laser == laser : info.Light == light)
            {
                fallback ??= info;
            }
        }

        return new LightsState(id, true, fallback == null ? component.SelectedMode : fallback.ModeIndex);
    }
}
