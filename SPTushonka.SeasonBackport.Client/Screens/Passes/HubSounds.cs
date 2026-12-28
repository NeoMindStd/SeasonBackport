using EFT.UI;
using EFT.UI.Seasons;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class HubSounds
{
    public static void ApplyToHub(GameObject hub)
    {
        Apply(hub);
        foreach (var page in hub.GetComponentsInChildren<BattlePassRewardPageView>(true))
        {
            Apply(page._viewTemplate.gameObject);
        }

        foreach (var page in hub.GetComponentsInChildren<SeasonRankRewardPageView>(true))
        {
            Apply(page._viewTemplate.gameObject);
        }

        foreach (var grid in hub.GetComponentsInChildren<SeasonRewardsGridView>(true))
        {
            Apply(grid._viewTemplate.gameObject);
        }

        foreach (var panel in hub.GetComponentsInChildren<BattlePassRewardReceivedPanel>(true))
        {
            panel._showSound = EUISoundType.BattlePassRewardReceived;
        }

        foreach (var details in hub.GetComponentsInChildren<SeasonalRewardDetailsView>(true))
        {
            details._rewardSound = EUISoundType.SeasonReward;
        }
    }

    public static void Apply(GameObject root)
    {
        foreach (var button in root.GetComponentsInChildren<ButtonFeedback>(true))
        {
            Set(button);
        }
    }

    public static void MutePageControls(BattlePassRewardPageControlsView controls)
    {
        Mute(controls._backButton);
        Mute(controls._forwardButton);
        Mute(controls._pageMarkerTemplate);
    }

    private static void Mute(Component button)
    {
        button.GetComponent<ButtonFeedback>()._onPointerClickSound = false;
    }

    private static void Set(ButtonFeedback button)
    {
        switch (button.name)
        {
            case "InfoButton":
            case "CraftInfo":
            case "ShowInfo":
            case "BarterInfo":
                button._clickSound = EUISoundType.SeasonInfoButtonClick;
                break;
            case "RaycastTarget":
            case "ProgressRewardTemplate_Season2":
                button._clickSound = EUISoundType.SeasonSmallRewardChooseButtonClick;
                break;
            case "NextButton":
            case "PreviousButton":
                button._clickSound = EUISoundType.SeasonPageTurnButtonClick;
                break;
            case "ContinueButton":
                button._clickSound = EUISoundType.SeasonRewardConfirmButtonClick;
                break;
            case "ToBPListButton":
                PassSounds.ApplySelect(button);
                break;
            case "RqycastTarget":
                button._onPointerEnterSound = false;
                button._onPointerClickSound = false;
                break;
            case var name when name.StartsWith("SeasonsRanksSelectorItem"):
                button._hoverSound = EUISoundType.SeasonBPRankButtonHover;
                button._onPointerClickSound = true;
                button._clickSound = EUISoundType.SeasonBPRankButtonClick;
                break;
        }
    }
}
