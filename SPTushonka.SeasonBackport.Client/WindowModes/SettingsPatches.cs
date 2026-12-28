using System;
using System.Reflection;
using Comfort.Common;
using EFT.Settings;
using EFT.Settings.Graphics;
using EFT.UI.Settings;
using HarmonyLib;
using Il2CppSystem.Threading.Tasks;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.WindowModes;

public class ChooseDisplayPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(GraphicsSettingsTab.__c__DisplayClass38_0),
            nameof(GraphicsSettingsTab.__c__DisplayClass38_0.Method_Internal_Task_Byte_PDM_0)
        );
    }

    [PatchPrefix]
    public static bool PatchPrefix(GraphicsSettingsTab.__c__DisplayClass38_0 __instance, byte displayIndex, ref Task __result)
    {
        var tab = __instance.__4__this;
        if (tab._originalSettings.DisplaySettings.Value.Display == displayIndex)
        {
            __result = Task.CompletedTask;
            return false;
        }

        var settings = tab._originalSettings.GetStoredDisplaySettings(displayIndex);
        settings.FullScreenMode = settings.FullScreenMode.ToSettingsMode();
        __result = MaximizedWindow.ChangeDisplay(tab, settings).ToIl2Cpp();
        return false;
    }
}

public class ChooseResolutionPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(GraphicsSettingsTab.__c__DisplayClass35_0),
            nameof(GraphicsSettingsTab.__c__DisplayClass35_0.Method_Internal_Task_EftResolution_PDM_0)
        );
    }

    [PatchPrefix]
    public static bool PatchPrefix(GraphicsSettingsTab.__c__DisplayClass35_0 __instance, EftResolution resolution, ref Task __result)
    {
        var tab = __instance.__4__this;
        var settings = tab._originalSettings.DisplaySettings.Value;
        if (settings.Resolution.Width == resolution.Width && settings.Resolution.Height == resolution.Height)
        {
            __result = Task.CompletedTask;
            return false;
        }

        settings.Resolution = resolution;
        settings.FullScreenMode = settings.FullScreenMode.ToSettingsMode();
        __result = tab.ChangeDisplaySettings(settings);
        return false;
    }
}

public class OpenSettingsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SettingsScreen), nameof(SettingsScreen.Show), [typeof(SettingsScreen.SettingsScreenController)]);
    }

    [PatchPostfix]
    public static void PatchPostfix(SettingsScreen __instance)
    {
        var display = Singleton<SettingsManager>.Instance.Graphics.Controller.Group.DisplaySettings;
        __instance.UI.AddDisposable(
            display.Subscribe(new Action<EftDisplaySettings>(settings => MaximizedWindow.ShowInOpenSettings(__instance, settings)))
        );
    }
}
