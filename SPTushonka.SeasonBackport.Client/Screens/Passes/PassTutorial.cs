using EFT;
using EFT.UI;
using EFT.UI.Seasons;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class PassTutorial
{
    private const string PrefsKey = "UITutorial/BattlePass";
    private const int SelectorStep = 7;

    // The panel asks for the key without the profile
    public static void LoadSeen()
    {
        PrefsUtils.SetBool(PrefsKey, PrefsUtils.GetBoolForProfile(PrefsKey));
    }

    public static void SetSelector(BattlePassUITutorial tutorial, RectTransform area)
    {
        tutorial._stepTargets[SelectorStep] = area;
        tutorial._hintAnchors[SelectorStep] = area.GetComponentInChildren<UITutorialHintAnchor>(true);
    }

    public static void Prepare(UITutorialController controller)
    {
        var data = controller._currentData;
        if (data == null || data.PrefsKey != PrefsKey)
        {
            return;
        }

        data.PrefsKey = PrefsUtils.GetKeyForProfile(PrefsKey);
        var tutorial = controller.GetComponentInParent<BattlePassUITutorial>(true);
        var step = new UITutorialController.UITutorialStepData
        {
            MainText = "UITutorial/BattlePass8",
            CompletionText = "UITutorial/PressAnyKey",
            Target = tutorial._stepTargets[SelectorStep],
            HintAnchor = tutorial._hintAnchors[SelectorStep],
        };
        data.Steps.Insert(data.Steps.Count - 1, step);
    }

    public static void Close(UITutorialController controller)
    {
        if (controller == null || controller._currentData == null)
        {
            return;
        }

        if (controller.TryGetCurrentStep(out var step))
        {
            Finish(controller, step);
            controller._completionSource?.TryComplete();
        }

        controller._currentData = null;
        controller.Close();
    }

    private static void Finish(UITutorialController controller, UITutorialController.UITutorialStepData step)
    {
        step.OnComplete();
        if (step.FocusArea != null)
        {
            step.FocusArea.Unsubscribe();
            step.FocusArea.gameObject.SetActive(false);
        }

        TakeBack(controller, controller._commonFocusArea);
        TakeBack(controller, controller._hintView);
        foreach (var canvas in controller._stepHighlightCanvas)
        {
            Object.Destroy(canvas);
        }

        controller._stepHighlightCanvas.Clear();
    }

    private static void TakeBack(UITutorialController controller, Component part)
    {
        part.transform.SetParent(controller.transform, true);
        part.gameObject.SetActive(false);
    }
}
