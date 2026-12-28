using System.Reflection;
using CommonAssets.Scripts.Game;
using EFT;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using EFT.UI;
using EFT.UI.BattleTimer;
using HarmonyLib;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Screens.Values;
using UnityEngine;
using DateTime = Il2CppSystem.DateTime;
using EVisitedStatus = EFT.UI.BattleTimer.ExitTimerPanel.EVisitedStatus;
using StringBuilder = Il2CppSystem.Text.StringBuilder;

namespace SPTushonka.SeasonBackport.Screens.Raid;

public class RaidMessagesLayoutPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ExtractionTimersPanel), nameof(ExtractionTimersPanel.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(ExtractionTimersPanel __instance)
    {
        UiValues.ApplyToChildren(__instance.transform.parent, "GameUIScene");
        UiValues.Apply(__instance._bufferZoneTimerPanelTemplate.transform, "Prefabs");
    }
}

public class ExitTipsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ExitTimerPanel), nameof(ExitTimerPanel.UpdateVisitedStatus));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ExitTimerPanel __instance)
    {
        __instance._pointStatusLabel.color = GetColor(__instance);
        if (__instance._isSecretExitTimer)
        {
            __instance._pointName.color = __instance._secretExitTextColor;
        }

        ExitTips.Show(__instance);
        return false;
    }

    private static Color GetColor(ExitTimerPanel panel)
    {
        if (panel._isSecretExitTimer)
        {
            return panel._secretExitTextColor;
        }

        if (ExfiltrationController.Instance.IsMyPlayerBanned())
        {
            return panel._lockedTextColor;
        }

        return panel._visited switch
        {
            EVisitedStatus.NotVisited => panel._notVisitedTextColor,
            EVisitedStatus.Visited => panel._visitedTextColor,
            _ => panel._lockedTextColor,
        };
    }
}

public class SecretExitNamePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ExitTimerPanel), nameof(ExitTimerPanel.OnLocaleUpdated));
    }

    [PatchPostfix]
    public static void PatchPostfix(ExitTimerPanel __instance)
    {
        if (__instance._point?.TryCast<SecretExfiltrationPoint>() == null)
        {
            return;
        }

        var name = __instance._side == EPlayerSide.Savage ? "EXIT" : "EXFIL";
        __instance._pointStatusLabel.text = $"{name.Localized()}{__instance._index:00}";
    }
}

public class ExitNumbersPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ExtractionTimersPanel), nameof(ExtractionTimersPanel.SetTime));
    }

    [PatchPrefix]
    public static void PatchPrefix(Il2CppReferenceArray<ExfiltrationPoint> __3, Il2CppReferenceArray<SecretExfiltrationPoint> __4)
    {
        ExitNumbers.Set(__3, __4);
    }
}

public class SecretExitNumberPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(ExitTimerPanel),
            nameof(ExitTimerPanel.Show),
            [
                typeof(DateTime),
                typeof(EPlayerSide),
                typeof(int),
                typeof(StringBuilder),
                typeof(string),
                typeof(int),
                typeof(ExfiltrationPoint),
                typeof(bool),
            ]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(ref int __2, ExfiltrationPoint __6)
    {
        if (__6?.TryCast<SecretExfiltrationPoint>() != null)
        {
            __2 = ExitNumbers.Get(__6);
        }
    }
}

public class ExitNumbersClearPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ExtractionTimersPanel), nameof(ExtractionTimersPanel.Close));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        ExitNumbers.Clear();
    }
}

public class ExitBlinkColorPatch : ModulePatch
{
    private static readonly Color32 Met = new(107, 211, 130, 200);
    private static readonly Color32 Unmet = new(186, 47, 43, 200);

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ExtractionTimersPanel), nameof(ExtractionTimersPanel.BlinkPointTimer));
    }

    [PatchPrefix]
    public static void PatchPrefix(ref Color __1)
    {
        __1 = __1.g > __1.r ? Met : Unmet;
    }
}

public class HeaderSlidePatch : ModulePatch
{
    private const float NarrowerClock = 21f;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ExtractionTimersPanel), nameof(ExtractionTimersPanel.Co_MovePanel));
    }

    // The game stops 143 pixels before the end of the header, the clock is only 122 wide
    [PatchPrefix]
    public static void PatchPrefix(ref Vector3 __1)
    {
        if (__1.x != 0f)
        {
            __1.x -= NarrowerClock;
        }
    }
}
