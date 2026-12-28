using System.Reflection;
using EFT.UI;
using EFT.UI.Insurance;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Layout;

public class TraderLayoutPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MenuUI), nameof(MenuUI.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(MenuUI __instance)
    {
        TraderLayout.Fit(__instance.TraderScreensGroup._traderDealScreen);
    }
}

public class ReconnectionLayoutPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ReconnectionScreen), nameof(ReconnectionScreen.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(ReconnectionScreen __instance)
    {
        ReconnectionLayout.Fit(__instance);
    }
}

public class InsurerLayoutPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemsToInsureScreen), nameof(ItemsToInsureScreen.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(ItemsToInsureScreen __instance)
    {
        var insurer = __instance._insurerParametersPanel.transform.Find("Repairer")?.GetComponent<LayoutElement>();
        if (insurer != null)
        {
            insurer.minWidth = 320f;
            insurer.minHeight = 110f;
            insurer.preferredWidth = 400f;
        }
    }
}
