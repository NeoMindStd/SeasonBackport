using System;
using EFT;
using EFT.UI;
using EFT.UI.Seasons;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class TutorialSteps
{
    private const int HighlightSortingOrder = 2;
    private const int TooltipSortingOrder = 3;

    private static readonly Vector2 Middle = new(0.5f, 0.5f);

    private static Il2CppStructArray<Vector3> _targetCorners;
    private static bool _keyEvent;

    public static void Start(UITutorialController controller)
    {
        if (!controller.TryGetCurrentStep(out var step))
        {
            return;
        }

        step.ShowHint(controller._hintView, $"[ {controller._currentStepId + 1}/{controller._currentData.Steps.Count} ]");
        if (step.FocusArea != null)
        {
            controller._commonFocusArea.gameObject.SetActive(false);
            step.FocusArea.gameObject.SetActive(true);
            step.FocusArea.Subscribe(new Action(controller.MainClick), new Action(controller.ShadowClick));
        }
        else
        {
            FitCommonFocusArea(controller, step.Target);
            controller._commonFocusArea.gameObject.SetActive(true);
        }

        // The controller is inactive until its first step has started, so it can't wait itself
        StaticManager.Instance.WaitOneFrame(new Action(() => Refresh(controller, step)));
        SetTooltipPosition(controller, step);
        step.OnStart();
        controller._stepStartTime = Il2CppSystem.DateTime.UtcNow;
    }

    public static void BeginKeyEvent()
    {
        _keyEvent = true;
    }

    public static void EndKeyEvent()
    {
        _keyEvent = false;
    }

    // The key that ends a step may not reach the next one
    public static bool Delay(UITutorialController controller)
    {
        if (!_keyEvent)
        {
            return false;
        }

        controller.WaitOneFrame(new Action(controller.CompleteStep));
        return true;
    }

    public static void ShowTooltip(UITutorialController.ForceShowTooltipUITutorialStepData step)
    {
        var tooltip = SeasonTooltip.Get();
        tooltip.Show(step.TooltipText);
        tooltip.LockPosition(step.TooltipPos);

        var canvas = tooltip.gameObject.AddComponent<Canvas>();
        canvas.overrideSorting = true;
        canvas.sortingOrder = TooltipSortingOrder;
        step._tooltipCanvas = canvas;
    }

    public static void CloseTooltip(UITutorialController.ForceShowTooltipUITutorialStepData step)
    {
        var tooltip = SeasonTooltip.Get();
        tooltip.UnlockPosition();
        tooltip.Close();
        UnityEngine.Object.Destroy(step._tooltipCanvas);
    }

    private static void SetTooltipPosition(UITutorialController controller, UITutorialController.UITutorialStepData step)
    {
        var tooltipStep = step.TryCast<UITutorialController.ForceShowTooltipUITutorialStepData>();
        if (tooltipStep != null)
        {
            tooltipStep.TooltipPos = controller.GetComponentInParent<BattlePassUITutorial>(true)._step4Tooltip.position;
        }
    }

    private static void Refresh(UITutorialController controller, UITutorialController.UITutorialStepData step)
    {
        if (controller == null || !controller.TryGetCurrentStep(out var current) || current.Pointer != step.Pointer)
        {
            return;
        }

        if (step.FocusArea == null)
        {
            FitCommonFocusArea(controller, step.Target);
        }

        if (step.HintAnchor != null)
        {
            HighlightObjects(controller, step.HintAnchor.ObjectsToHighlight);
        }
    }

    private static void HighlightObjects(UITutorialController controller, Il2CppReferenceArray<GameObject> targets)
    {
        if (targets == null)
        {
            return;
        }

        foreach (var target in targets)
        {
            var canvas = target.AddComponent<Canvas>();
            controller._stepHighlightCanvas.Add(canvas);
            canvas.overrideSorting = true;
            canvas.sortingOrder = HighlightSortingOrder;
        }
    }

    private static void FitCommonFocusArea(UITutorialController controller, RectTransform target)
    {
        _targetCorners ??= new Il2CppStructArray<Vector3>(4);
        target.GetWorldCorners(_targetCorners);

        var area = controller._commonFocusArea.transform.Cast<RectTransform>();
        var min = area.parent.InverseTransformPoint(_targetCorners[0]);
        var max = area.parent.InverseTransformPoint(_targetCorners[2]);
        area.anchorMin = Middle;
        area.anchorMax = Middle;
        area.pivot = Middle;
        area.sizeDelta = new Vector2(max.x - min.x, max.y - min.y);
        area.localPosition = (min + max) * 0.5f;
    }
}
