using System;
using BepInEx.Logging;
using EFT.Settings.Graphics;
using EFT.UI.Settings;
using UnityEngine;

namespace SPTushonka.SeasonBackport.WindowModes;

public static class WindowModesFeature
{
    internal static ManualLogSource Log { get; private set; }

    public static void Enable(ManualLogSource logger)
    {
        Log = logger;
        GraphicsSettingsTab.__c.__9__37_0 = new Func<EftDisplaySettings, FullScreenMode>(settings =>
            settings.FullScreenMode.ToSettingsMode()
        );
        new WriteModePatch().Enable();
        new SuitableResolutionPatch().Enable();
        new ResolutionListPatch().Enable();
        new EnterMaximizedPatch().Enable();
        new MaximizedChangePatch().Enable();
        new LeaveMaximizedPatch().Enable();
        new StoreSettingsPatch().Enable();
        new SwitchDisplayPatch().Enable();
        new ChooseDisplayPatch().Enable();
        new ChooseResolutionPatch().Enable();
        new OpenSettingsPatch().Enable();
    }
}
