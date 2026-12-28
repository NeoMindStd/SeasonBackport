using System;
using System.Reflection;
using EFT.UI;
using EFT.UI.Seasons;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class PassTutorialSeenPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassPanel), nameof(BattlePassPanel.Show));
    }

    [PatchPrefix]
    public static void PatchPrefix()
    {
        PassTutorial.LoadSeen();
    }

    [PatchPostfix]
    public static void PatchPostfix(BattlePassPanel __instance)
    {
        var controller = __instance._tutorial._tutorialController;
        __instance.UI.AddDisposable((Il2CppSystem.Action)new Action(() => PassTutorial.Close(controller)));
    }
}

public class PassTutorialShowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassUITutorial), nameof(BattlePassUITutorial.Show));
    }

    [PatchPrefix]
    public static void PatchPrefix(BattlePassUITutorial __instance)
    {
        PassTutorial.Close(__instance._tutorialController);
        ItemUiContext.Instance.Tooltip.Close();
        SeasonTooltip.Get().Close();
    }
}

public class TutorialStepPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(UITutorialController), nameof(UITutorialController.StartNextStep));
    }

    [PatchPrefix]
    public static bool PatchPrefix(UITutorialController __instance)
    {
        PassTutorial.Prepare(__instance);
        TutorialSteps.Start(__instance);
        return false;
    }
}

public class TutorialKeyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(UITutorialController), nameof(UITutorialController.OnGUI));
    }

    [PatchPrefix]
    public static void PatchPrefix()
    {
        TutorialSteps.BeginKeyEvent();
    }

    [PatchFinalizer]
    public static void PatchFinalizer()
    {
        TutorialSteps.EndKeyEvent();
    }
}

public class TutorialStepEndPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(UITutorialController), nameof(UITutorialController.CompleteStep));
    }

    [PatchPrefix]
    public static bool PatchPrefix(UITutorialController __instance)
    {
        return !TutorialSteps.Delay(__instance);
    }
}

public class TutorialTooltipShowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(UITutorialController.ForceShowTooltipUITutorialStepData),
            nameof(UITutorialController.ForceShowTooltipUITutorialStepData.OnStart)
        );
    }

    [PatchPrefix]
    public static bool PatchPrefix(UITutorialController.ForceShowTooltipUITutorialStepData __instance)
    {
        TutorialSteps.ShowTooltip(__instance);
        return false;
    }
}

public class TutorialTooltipClosePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(UITutorialController.ForceShowTooltipUITutorialStepData),
            nameof(UITutorialController.ForceShowTooltipUITutorialStepData.OnComplete)
        );
    }

    [PatchPrefix]
    public static bool PatchPrefix(UITutorialController.ForceShowTooltipUITutorialStepData __instance)
    {
        TutorialSteps.CloseTooltip(__instance);
        return false;
    }
}
