using System.Reflection;
using EFT.UI;
using EFT.UI.Seasons;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class NewStyleSoundPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(DefaultUiButtonNewStyle), nameof(DefaultUiButtonNewStyle.UpdateState));
    }

    [PatchPrefix]
    public static void PatchPrefix(DefaultUiButtonNewStyle __instance)
    {
        NewStyleSounds.Update(__instance);
    }
}

public class DisabledButtonHoverPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ButtonFeedback), nameof(ButtonFeedback.PointerEnterHandler), []);
    }

    [PatchPrefix]
    public static void PatchPrefix(ButtonFeedback __instance, out bool __state)
    {
        __state = __instance._onPointerEnterSound && SeasonButtons.IsDisabled(__instance);
        if (__state)
        {
            __instance._onPointerEnterSound = false;
        }
    }

    [PatchFinalizer]
    public static void PatchFinalizer(ButtonFeedback __instance, bool __state)
    {
        if (__state)
        {
            __instance._onPointerEnterSound = true;
        }
    }
}

public class DisabledButtonClickPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ButtonFeedback), nameof(ButtonFeedback.PlayPointerClickSound));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ButtonFeedback __instance)
    {
        return !SeasonButtons.IsDisabled(__instance);
    }
}

internal static class SeasonButtons
{
    public static bool IsDisabled(ButtonFeedback feedback)
    {
        var button = feedback.GetComponent<Button>();
        return button != null && !button.IsInteractable() && IsOnSeasonScreen(feedback);
    }

    private static bool IsOnSeasonScreen(ButtonFeedback feedback)
    {
        return feedback.GetComponentInParent<SeasonsHubScreen>() != null
            || feedback.GetComponentInParent<SeasonsIntroScreen>() != null
            || feedback.GetComponentInParent<SeasonsLeaguesTutorialScreen>() != null
            || feedback.GetComponentInParent<BattlePassExchangeWindow>() != null;
    }
}
