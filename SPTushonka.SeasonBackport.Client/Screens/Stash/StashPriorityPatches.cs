using System;
using System.Reflection;
using EFT;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Stash;

internal static class StashPriority
{
    private const string OffText = "Tooltips/Priority/PriorityDescription";
    private const string OnText = "Tooltips/Priority/StashIsPriority";

    public static void Show(SimpleStashPanel panel, bool isPriority)
    {
        var button = panel._priorityButton;
        if (button == null)
        {
            return;
        }

        button.Interactable = true;
        button.SetValueSilently(isPriority);

        var text = isPriority ? OnText : OffText;
        if (text.Localized() != text)
        {
            button.GetComponentInChildren<HoverTooltipArea>(true)?.SetMessageText(text);
        }
    }
}

public class PriorityButtonPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SimpleStashPanel), nameof(SimpleStashPanel.Show));
    }

    [PatchPostfix]
    public static void PatchPostfix(SimpleStashPanel __instance)
    {
        var button = __instance._priorityButton;
        if (button != null && button.gameObject.activeSelf)
        {
            __instance.UI.SubscribeEvent(button.OnToggle, (Action<bool>)(_ => StashPriority.Show(__instance, true)));
        }
    }
}

public class PriorityWindowChangedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SimpleStashPanel), nameof(SimpleStashPanel.PriorityGridWindowStateChanged));
    }

    [PatchPrefix]
    public static bool PatchPrefix(SimpleStashPanel __instance, GridWindowContext gridWindow)
    {
        StashPriority.Show(__instance, gridWindow == null);
        return false;
    }
}
