using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.InputSystem;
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

// The game closes only this screen, which leads back to a hub that opened the list of passes before
public class HubBackPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        // The Back button calls it as a listener
#pragma warning disable SPT0001
        return AccessTools.Method(typeof(SeasonsHubScreen), nameof(SeasonsHubScreen.CloseScreen));
#pragma warning restore SPT0001
    }

    [PatchPrefix]
    public static bool PatchPrefix(SeasonsHubScreen __instance)
    {
        if (__instance is BattlePassListScreen)
        {
            return true;
        }

        __instance.ScreenController.ReturnToRootScreen().HandleExceptions();
        return false;
    }
}

public class HubEscapePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SeasonsHubScreen), nameof(SeasonsHubScreen.TranslateCommand));
    }

    [PatchPrefix]
    public static bool PatchPrefix(SeasonsHubScreen __instance, ECommand command, ref InputNode.ETranslateResult __result)
    {
        if (command != ECommand.Escape || __instance is BattlePassListScreen)
        {
            return true;
        }

        Singleton<GUISounds>.Instance.PlayUISound(EUISoundType.MenuEscape);
        __instance.CloseScreen();
        __result = InputNode.ETranslateResult.BlockAll;
        return false;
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
