using EFT.UI;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class ExchangeWindowSounds
{
    public static void Add(Component window)
    {
        foreach (var child in window.GetComponentsInChildren<RectTransform>(true))
        {
            if (child.GetComponent<ButtonFeedback>() != null)
            {
                continue;
            }

            switch (child.name)
            {
                case "Info":
                    Add(child, true, EUISoundType.SeasonInfoButtonClick);
                    break;
                case "Close Button":
                    Add(child, true, EUISoundType.ButtonClick);
                    break;
                case "DocumentViewTemplate":
                case "BattlePassExchangeDocumentViewSlot":
                    Add(child, true, EUISoundType.None);
                    break;
                case var name
                    when name.StartsWith("TargetPlaceholder") || name.StartsWith("SourcePlaceholder") || name.StartsWith("SlotPlaceholder"):
                    Add(child, false, EUISoundType.SeasonInfoButtonClick);
                    break;
            }
        }
    }

    private static void Add(RectTransform target, bool hover, EUISoundType click)
    {
        var feedback = target.gameObject.AddComponent<ButtonFeedback>();
        feedback._onPointerEnterSound = hover;
        feedback._onPointerClickSound = click != EUISoundType.None;
        feedback._clickSound = click;
    }
}
