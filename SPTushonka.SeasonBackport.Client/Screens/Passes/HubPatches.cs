using System.Reflection;
using EFT;
using EFT.UI;
using EFT.UI.Seasons;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class HubShowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(SeasonsHubScreen),
            nameof(SeasonsHubScreen.Show),
            [typeof(SeasonsHubScreen.SeasonsHubScreenController)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(SeasonsHubScreen __instance, SeasonsHubScreen.SeasonsHubScreenController __0)
    {
        PassHub.Prepare(__instance, __0);
    }
}

// The tabs of the second season stand in a layout group, so a tab that moves in the hierarchy changes its place
public class HubTabOrderPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Constructor(typeof(TabGroup), [typeof(Il2CppReferenceArray<Tab>), typeof(Tab), typeof(bool)]);
    }

    [PatchPrefix]
    public static void PatchPrefix(Il2CppReferenceArray<Tab> __0, ref bool __2)
    {
        if (__0.Length > 0 && PassHub.IsFirstTab(__0[0]))
        {
            __2 = false;
        }
    }
}

public class SeasonTilePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MainMenuShowOperation), nameof(MainMenuShowOperation.ShowSeasonsHubScreen));
    }

    [PatchPrefix]
    public static bool PatchPrefix(MainMenuShowOperation __instance)
    {
        if (SeasonWidgetRouter.GetTarget(__instance._session) == ESeasonWidgetTarget.SeasonsHub)
        {
            return true;
        }

        SeasonScreens.ShowBattlePassList(__instance._session, __instance._seasonalRewardController);
        return false;
    }
}
