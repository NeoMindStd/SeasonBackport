using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Gps;

public class ShowGpsPanelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LocationTimeUIPanel), nameof(LocationTimeUIPanel.Show));
    }

    [PatchPostfix]
    public static void PatchPostfix(LocationTimeUIPanel __instance)
    {
        GpsUiPanel.Show(__instance);
    }
}

public class HideGpsPanelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LocationTimeUIPanel), nameof(LocationTimeUIPanel.Hide));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        GpsUiPanel.Hide();
    }
}
