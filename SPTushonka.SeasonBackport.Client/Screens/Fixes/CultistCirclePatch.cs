using System;
using System.Reflection;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Hideout;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

public class CultistCirclePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(HideoutCircleOfCultistsScreen), nameof(HideoutCircleOfCultistsScreen.OnDonateButtonClick));
    }

    [PatchPrefix]
    public static bool PatchPrefix(HideoutCircleOfCultistsScreen __instance)
    {
        _ = Donate(__instance);
        return false;
    }

    private static async Task Donate(HideoutCircleOfCultistsScreen screen)
    {
        try
        {
            var hideout = Singleton<HideoutRepresentation>.Instance;
            StartProducing(hideout, screen);
            await hideout.StartCultistsProduction().AsManaged();
            screen.ScreenController.CloseScreen();
        }
        catch (Exception ex)
        {
            ScreensFeature.Log.LogError(ex);
        }
    }

    // The ritual runs on the server, so it goes on when the area can't show its progress
    private static void StartProducing(HideoutRepresentation hideout, HideoutCircleOfCultistsScreen screen)
    {
        try
        {
            hideout.ProductionController.GetAreaProducers(screen._mainAreaData)[0].StartProducing(screen._productionScheme);
        }
        catch (Exception ex)
        {
            ScreensFeature.Log.LogError(ex);
        }
    }
}
