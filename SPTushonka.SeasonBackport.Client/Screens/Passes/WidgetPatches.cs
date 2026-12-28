using System.Reflection;
using EFT;
using EFT.SeasonalRewards;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class MenuShowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.FirstMethod(
            typeof(MenuScreen),
            method => method.Name == nameof(MenuScreen.Show) && method.GetParameters().Length == 5
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(MenuScreen __instance, Profile profile)
    {
        PassSounds.Register();
        PassSounds.ApplySelect(__instance._changeGameModeButton);
        SeasonScreens.Register();
        SeasonPasses.Load();
        if (profile != null)
        {
            PassWidget.Prepare(__instance);
        }
    }

    [PatchPostfix]
    public static void PatchPostfix(MenuScreen __instance, Profile profile, SeasonalRewardController seasonalRewardController)
    {
        if (profile != null)
        {
            PassWidget.ShowWithoutPass(__instance, profile, seasonalRewardController);
        }
    }
}

public class WidgetBlocksPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SeasonWidget), nameof(SeasonWidget.ApplyBlocksVisibility));
    }

    [PatchPrefix]
    public static void PatchPrefix(SeasonWidget __instance)
    {
        PassWidget.Fill(__instance);
    }

    [PatchPostfix]
    public static void PatchPostfix(SeasonWidget __instance)
    {
        if (__instance._timerBlock != null && __instance._endTimestamp <= 0)
        {
            __instance._timerBlock.SetActive(false);
        }
    }
}

public class WidgetRefreshPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SeasonWidget), nameof(SeasonWidget.RefreshContent));
    }

    [PatchPrefix]
    public static void PatchPrefix(SeasonWidget __instance)
    {
        PassWidget.Fill(__instance);
    }
}
