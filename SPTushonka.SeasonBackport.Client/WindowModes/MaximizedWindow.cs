using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Settings;
using EFT.Settings.Graphics;
using EFT.UI.Settings;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;

namespace SPTushonka.SeasonBackport.WindowModes;

internal static class MaximizedWindow
{
    private static bool _maximizeAfterSwitch;

    public static bool IsShown
    {
        get { return Screen.fullScreenMode == FullScreenMode.MaximizedWindow; }
    }

    public static EftResolution WindowSize
    {
        get { return new EftResolution(Screen.width, Screen.height); }
    }

    // The settings list no maximised window
    public static FullScreenMode ToSettingsMode(this FullScreenMode mode)
    {
        return mode == FullScreenMode.MaximizedWindow ? FullScreenMode.Windowed : mode;
    }

    public static bool HasChanged(GraphicsSettingsController controller)
    {
        var settings = controller.Group.DisplaySettings.Value;
        if (settings.Resolution.Width != Screen.width || settings.Resolution.Height != Screen.height)
        {
            return true;
        }

        return Time.time - controller._lastCheckTime >= GraphicsSettingsController.CheckDelay
            && settings.Display != EFTDisplayHelper.MainWindowDisplayInfoIndex();
    }

    public static void Enter(GraphicsSettingsController controller)
    {
        _ = Apply(controller, EFTDisplayHelper.CurrentDisplaySettings());
    }

    // A window that is no longer maximised keeps the size it has now and not the stored one
    public static void Leave(GraphicsSettingsController controller)
    {
        var settings = EFTDisplayHelper.CurrentDisplaySettings();
        var largest = EFTDisplayHelper.SuitableResolution();
        if (settings.Resolution.Width > largest.Width || settings.Resolution.Height > largest.Height)
        {
            settings.Resolution = largest;
        }

        _ = Apply(controller, settings);
    }

    public static async Task ChangeDisplay(GraphicsSettingsTab tab, EftDisplaySettings settings)
    {
        if (IsShown)
        {
            tab._originalSettings.InApplyDisplaySettingsProcess = true;
            await EFTDisplayHelper.SetResolution(Screen.width, Screen.height, FullScreenMode.Windowed).AsManaged();
        }

        await tab.ChangeDisplaySettings(settings).AsManaged();
    }

    public static void MaximizeAfterSwitch()
    {
        _maximizeAfterSwitch = true;
    }

    public static void OnApplied(EftDisplaySettings settings)
    {
        if (!_maximizeAfterSwitch)
        {
            return;
        }

        _maximizeAfterSwitch = false;
        EFTDisplayHelper.SetResolution(settings.Resolution.Width, settings.Resolution.Height, FullScreenMode.MaximizedWindow);
    }

    public static void ShowInOpenSettings(SettingsScreen screen, EftDisplaySettings settings)
    {
        var shown = screen.ScreenController.TempSettings.Graphics.DisplaySettings;
        if (settings.FullScreenMode == FullScreenMode.MaximizedWindow || shown.Value.FullScreenMode == FullScreenMode.MaximizedWindow)
        {
            shown.Value = settings;
        }
    }

    private static async Task Apply(GraphicsSettingsController controller, EftDisplaySettings settings)
    {
        try
        {
            await controller.Group.DisplaySettings.SetValue(settings).AsManaged();
            await Singleton<SettingsManager>.Instance.Graphics.Save().AsManaged();
        }
        catch (Exception ex)
        {
            WindowModesFeature.Log.LogError(ex);
        }
    }
}
