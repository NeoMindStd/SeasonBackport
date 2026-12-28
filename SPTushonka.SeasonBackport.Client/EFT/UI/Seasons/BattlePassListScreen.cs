using System;
using System.Collections.Generic;
using EFT.InputSystem;
using EFT.SeasonalRewards;
using EFT.UI.Screens;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.Screens.Passes;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Seasons;

// An injected class can't close a generic screen over itself, so the screen takes the closed base of the hub
public class BattlePassListScreen(IntPtr pointer) : SeasonsHubScreen(pointer)
{
    private const EEftScreenType BattlePassList = (EEftScreenType)60;

    private BattlePassListPanel _panel;
    private List<BattlePassListCardData> _shownCards = [];
    private SeasonsHubScreenController _controller;

    public static BattlePassListScreen Create(SeasonsHubScreen hub)
    {
        var root = new GameObject(nameof(BattlePassListScreen), Il2CppType.Of<RectTransform>()) { layer = hub.gameObject.layer };
        root.SetActive(false);

        var rect = root.GetComponent<RectTransform>();
        rect.SetParent(hub.transform.parent, false);
        rect.SetSiblingIndex(hub.transform.GetSiblingIndex() + 1);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;

        root.AddComponent<CanvasGroup>();
        root.AddComponent<Canvas>().additionalShaderChannels = hub.GetComponent<Canvas>().additionalShaderChannels;
        root.AddComponent<GraphicRaycaster>();

        var screen = root.AddComponent<BattlePassListScreen>();
        screen._panel = new BattlePassListPanel(rect);
        screen._panel.OnPlayRequested += screen.HandlePlayRequested;
        screen._panel.OnBackRequested += screen.CloseScreen;
        EftScreenManager.Instance._screens[BattlePassList] = screen;
        return screen;
    }

    public override void Show(SeasonsHubScreenController controller)
    {
        UI.Dispose();
        _controller = controller;
        var storage = SeasonPasses.Storage;
        storage.OnChanged += ShowCards;
        UI.AddDisposable((Il2CppSystem.Action)new Action(_panel.Close));
        UI.AddDisposable((Il2CppSystem.Action)new Action(MarkShownCardsAsViewed));
        UI.AddDisposable((Il2CppSystem.Action)new Action(() => storage.OnChanged -= ShowCards));
        ShowGameObject();
        storage.RefreshList();
    }

    public override ETranslateResult TranslateCommand(ECommand command)
    {
        if (command != ECommand.Escape)
        {
            return GetDefaultBlockResult(command);
        }

        CloseScreen();
        return ETranslateResult.BlockAll;
    }

    private void ShowCards()
    {
        _shownCards = BattlePassListBuilder.Build(SeasonPasses.Storage, _controller.BattlePassController);
        _panel.Show(_shownCards);
    }

    private void MarkShownCardsAsViewed()
    {
        BattlePassListBuilder.MarkAsViewed(_shownCards);
        _shownCards = [];
    }

    private void HandlePlayRequested(BattlePassListCardData card)
    {
        if (!card.IsSelected && !SeasonPasses.Storage.Select(card.Id))
        {
            return;
        }

        var hub = new SeasonsHubScreenController(_controller.Session, _controller.SeasonalRewardController)
        {
            InitialTab = EHubTab.BattlePass,
        };
        hub.ShowScreen(EScreenState.Queued);
    }

    public class BattlePassListScreenController : SeasonsHubScreenController
    {
        public BattlePassListScreenController(IntPtr pointer)
            : base(pointer) { }

        public BattlePassListScreenController(IEftSession session, SeasonalRewardControllerClient seasonalRewardController)
            : base(ClassInjector.DerivedConstructorPointer<BattlePassListScreenController>())
        {
            ClassInjector.DerivedConstructorBody(this);
            ClassInjector.InvokeBaseConstructor<SeasonsHubScreenController>(this, session, seasonalRewardController);
        }

        public override EEftScreenType ScreenType
        {
            get { return BattlePassList; }
        }
    }
}
