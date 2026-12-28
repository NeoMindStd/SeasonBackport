using System.Reflection;
using EFT.Settings.Graphics;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using Newtonsoft.Json;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.WindowModes;

public class WriteModePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(FullScreenModeJsonConverter),
            nameof(FullScreenModeJsonConverter.WriteJson),
            [typeof(JsonWriter), typeof(FullScreenMode), typeof(JsonSerializer)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(ref FullScreenMode value)
    {
        value = value.ToSettingsMode();
    }
}

public class SuitableResolutionPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EFTDisplayHelper), nameof(EFTDisplayHelper.SuitableResolution));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ref EftResolution __result)
    {
        if (!MaximizedWindow.IsShown)
        {
            return true;
        }

        __result = MaximizedWindow.WindowSize;
        return false;
    }
}

public class ResolutionListPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EFTDisplayHelper), nameof(EFTDisplayHelper.GetResolutions));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ref HashSet<EftResolution> __result)
    {
        if (!MaximizedWindow.IsShown)
        {
            return true;
        }

        var resolutions = new HashSet<EftResolution>();
        EFTDisplayHelper.SelectWindowModeResolutions(resolutions, Screen.width > Screen.height);
        resolutions.Add(MaximizedWindow.WindowSize);
        __result = resolutions;
        return false;
    }
}

public class EnterMaximizedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GraphicsSettingsController), nameof(GraphicsSettingsController.CheckAltEnterFromWindow));
    }

    [PatchPrefix]
    public static bool PatchPrefix(GraphicsSettingsController __instance)
    {
        if (!MaximizedWindow.IsShown)
        {
            return true;
        }

        MaximizedWindow.Enter(__instance);
        return false;
    }
}

public class MaximizedChangePatch : ModulePatch
{
    // The game runs this every frame while the window mode stays the same
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GraphicsSettingsController), nameof(GraphicsSettingsController.CheckDisplayOff));
    }

    [PatchPrefix]
    public static bool PatchPrefix(GraphicsSettingsController __instance)
    {
        if (!MaximizedWindow.IsShown || !MaximizedWindow.HasChanged(__instance))
        {
            return true;
        }

        MaximizedWindow.Enter(__instance);
        return false;
    }
}

public class LeaveMaximizedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GraphicsSettingsController), nameof(GraphicsSettingsController.CheckAltEnterToWindow));
    }

    [PatchPrefix]
    public static bool PatchPrefix(GraphicsSettingsController __instance)
    {
        if (__instance.Group.DisplaySettings.Value.FullScreenMode != FullScreenMode.MaximizedWindow)
        {
            return true;
        }

        MaximizedWindow.Leave(__instance);
        return false;
    }
}

public class StoreSettingsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GraphicsSettingsGroup), nameof(GraphicsSettingsGroup.StoreDisplaySettings));
    }

    [PatchPrefix]
    public static bool PatchPrefix(EftDisplaySettings displaySettings)
    {
        MaximizedWindow.OnApplied(displaySettings);
        return displaySettings.FullScreenMode != FullScreenMode.MaximizedWindow;
    }
}

public class SwitchDisplayPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(GraphicsSettingsController),
            nameof(GraphicsSettingsController.SwitchDisplay),
            [typeof(EftDisplaySettings), typeof(DisplayInfo)]
        );
    }

    // The game has no way to switch to a maximised window on another display
    [PatchPrefix]
    public static void PatchPrefix(ref EftDisplaySettings settings)
    {
        if (settings.FullScreenMode == FullScreenMode.MaximizedWindow)
        {
            settings.FullScreenMode = FullScreenMode.Windowed;
            MaximizedWindow.MaximizeAfterSwitch();
        }
    }
}
