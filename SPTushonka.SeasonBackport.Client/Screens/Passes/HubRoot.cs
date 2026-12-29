using EFT.UI;
using Il2CppInterop.Runtime;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal sealed class HubRoot
{
    private const string TutorialTooltipKey = "UI/BattlePass/TutorialTooltip";

    // Size of the picture in the pass, which the reward window covers
    private static readonly Vector2 _rewardImageSize = new(896f, 744f);

    private readonly GameObject _root;

    private HubRoot(SeasonsHubScreen screen)
    {
        View = new SeasonsHubView(screen);
        _root = new GameObject("SeasonOneHub", Il2CppType.Of<RectTransform>());
        ListButton = AddSelector();
        MoveContent(screen.transform);

        HubSounds.MutePageControls(View.BattlePassTab._rewardPageControls);
    }

    private HubRoot(GameObject root)
    {
        _root = root;

        var links = root.GetComponent<PrefabLinks>();
        View = new SeasonsHubView(links);
        HasSeasonTabs = true;
        var panel = View.BattlePassTab;
        ListButton = links.Find<Button>(panel.name + "|BattlePassPanel._battlePassesListButton");
        panel._tutorial._step8FocusArea = PrefabLinks.Find<UITutorialFocusArea>(panel._tutorial, "_finalFocusArea");
        panel._tutorialButton.gameObject.AddComponent<HoverTooltipAreaBattlepass>().SetMessageText(TutorialTooltipKey);
        panel._rewardReceivedPanel._image.rectTransform.sizeDelta = _rewardImageSize;

        HubSounds.ApplyToHub(root);
    }

    public SeasonsHubView View { get; }

    public Button ListButton { get; }

    public bool HasSeasonTabs { get; }

    public static HubRoot FromScreen(SeasonsHubScreen screen)
    {
        return new HubRoot(screen);
    }

    public static HubRoot FromBundle(Transform parent)
    {
        return new HubRoot(PassAssets.SeasonTwoHub.Create("SeasonTwoHub", parent));
    }

    public void Attach(SeasonsHubScreen screen, bool currentSeason)
    {
        screen._backButton = View.BackButton;
        screen._tabBattlePass = View.TabBattlePass;
        screen._tabAboutSeason = View.TabAboutSeason;
        screen._tabLeagues = View.TabLeagues;
        screen._aboutSeasonTab = View.AboutSeasonTab;
        screen._leaguesTab = View.LeaguesTab;
        screen._battlePassTab = View.BattlePassTab;
        screen._children = View.Children;

        View.TabAboutSeason.gameObject.SetActive(HasSeasonTabs && currentSeason);
        View.TabLeagues.gameObject.SetActive(HasSeasonTabs && currentSeason);
    }

    public void SetActive(bool active)
    {
        _root.SetActive(active);
    }

    private void MoveContent(Transform screen)
    {
        var rect = _root.GetComponent<RectTransform>();
        rect.SetParent(screen, false);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        while (screen.GetChild(0) != rect)
        {
            screen.GetChild(0).SetParent(rect, false);
        }
    }

    private Button AddSelector()
    {
        var panel = View.BattlePassTab;
        var selector = PassAssets.List.Create("SeasonSelector", panel.transform);

        // The tutorial still measures the old header, so it stays active
        var old = panel._tutorialButton.transform.parent.gameObject.AddComponent<CanvasGroup>();
        old.alpha = 0f;
        old.blocksRaycasts = false;

        selector.transform.SetSiblingIndex(old.transform.GetSiblingIndex() + 1);
        panel._tutorialButton = selector.transform.Find("Content/InfoButton").GetComponent<Button>();
        PassTutorial.SetSelector(panel._tutorial, selector.transform.Find("TutorialArea (Step8)").GetComponent<RectTransform>());
        HubSounds.Apply(selector);
        return selector.transform.Find("ToBPListButton").GetComponent<Button>();
    }
}
