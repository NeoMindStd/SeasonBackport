using System.Reflection;
using EFT.UI.Settings;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

// The locales have no text for "Resampling:"
public class ResamplingLabelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GraphicsSettingsTab), nameof(GraphicsSettingsTab.ShowResampling));
    }

    [PatchPostfix]
    public static void PatchPostfix(GraphicsSettingsTab __instance)
    {
        // The index can lie behind the last row, which is where the game puts the new one then
        var rows = __instance._settingsContainer;
        var row = rows.GetChild(Mathf.Min(__instance._currentControlIndex, rows.childCount - 1));
        row.GetComponent<SettingControl>().SetText("Resampling");
    }
}
