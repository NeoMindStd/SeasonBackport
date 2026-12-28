using System.Reflection;
using EFT;
using EFT.SeasonBP;
using EFT.UI;
using EFT.UI.Seasons;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class ExchangeWindowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(BattlePassExchangeWindow),
            nameof(BattlePassExchangeWindow.Show),
            [typeof(BattlePass), typeof(BattlePassController), typeof(IImageLoader)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(BattlePassExchangeWindow __instance)
    {
        ExchangeWindowSounds.Add(__instance);
        foreach (var image in __instance.GetComponentsInChildren<Image>(true))
        {
            if (image.name == "Frame" && image.GetComponent<PixelPerfectSpriteScaler>() == null)
            {
                image.gameObject.AddComponent<PixelPerfectSpriteScaler>();
            }
        }
    }
}

public class HandoverWindowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(BattlePassUniversalDocumentsHandoverWindow),
            nameof(BattlePassUniversalDocumentsHandoverWindow.Show),
            [typeof(BattlePassController.BattlePassRewardHandover), typeof(BattlePassController), typeof(IImageLoader)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(BattlePassUniversalDocumentsHandoverWindow __instance)
    {
        ExchangeWindowSounds.Add(__instance);
    }
}
