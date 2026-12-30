using BepInEx.Logging;
using EFT.UI;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.Screens.Backgrounds;
using SPTushonka.SeasonBackport.Screens.Characters;
using SPTushonka.SeasonBackport.Screens.Fixes;
using SPTushonka.SeasonBackport.Screens.Layout;
using SPTushonka.SeasonBackport.Screens.Loading;
using SPTushonka.SeasonBackport.Screens.Passes;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using SPTushonka.SeasonBackport.Screens.Raid;
using SPTushonka.SeasonBackport.Screens.Stash;
using SPTushonka.SeasonBackport.Screens.Video;

namespace SPTushonka.SeasonBackport.Screens;

public static class ScreensFeature
{
    internal static ManualLogSource Log { get; private set; }

    public static void Enable(ManualLogSource logger)
    {
        Log = logger;
        ClassInjector.RegisterTypeInIl2Cpp<TraderHandbookFilterPanel>();
        ClassInjector.RegisterTypeInIl2Cpp<FilterTabGroup>();
        new MenuUIStashStripPatch().Enable();
        new CommonUIStashStripPatch().Enable();
        new HandbookFilterTabGroupPatch().Enable();
        new FilterTabGroupPatch().Enable();
        new SelectedTabClickPatch().Enable();
        new FilterTabClickPatch().Enable();
        new SellingTableGrowPatch().Enable();
        new UnprepareSellItemPatch().Enable();
        new ClearSellItemsPatch().Enable();
        new PriorityButtonPatch().Enable();
        new PriorityWindowChangedPatch().Enable();
        new SortingTableShowPatch().Enable();
        new GridWindowClosePatch().Enable();
        new WeaponStandEquipPatch().Enable();

        new TraderLayoutPatch().Enable();
        new ReconnectionLayoutPatch().Enable();
        new InsurerLayoutPatch().Enable();
        new RaidPanelLayoutPatch().Enable();
        new AmmoDetailsPatch().Enable();
        new RaidMessagesLayoutPatch().Enable();
        new ExitTipsPatch().Enable();
        new SecretExitNamePatch().Enable();
        new ExitNumbersPatch().Enable();
        new SecretExitNumberPatch().Enable();
        new ExitNumbersClearPatch().Enable();
        new ExitBlinkColorPatch().Enable();
        new HeaderSlidePatch().Enable();

        ClassInjector.RegisterTypeInIl2Cpp<PrefabLinks>();
        PassAssets.Init(logger);
        PassSounds.Init(logger);
        PassSession.WatchFields();
        UnlockedDocuments.Init();
        new MenuDestroyPatch().Enable();
        new HubShowPatch().Enable();
        new HubBackPatch().Enable();
        new HubEscapePatch().Enable();
        new HubTabOrderPatch().Enable();
        new SeasonTilePatch().Enable();
        new PassTutorialSeenPatch().Enable();
        new PassTutorialShowPatch().Enable();
        new TutorialStepPatch().Enable();
        new TutorialKeyPatch().Enable();
        new TutorialStepEndPatch().Enable();
        new TutorialTooltipShowPatch().Enable();
        new TutorialTooltipClosePatch().Enable();
        new RewardTileStatePatch().Enable();
        new RewardTileStatusPatch().Enable();
        new PageSoundPatch().Enable();
        new RewardsBackgroundPatch().Enable();
        new RewardsCaptionPatch().Enable();
        new ModifiersScrollPatch().Enable();
        new MenuShowPatch().Enable();
        new WidgetBlocksPatch().Enable();
        new WidgetRefreshPatch().Enable();
        new DocumentsTooltipPatch().Enable();
        new DocumentItemTooltipPatch().Enable();
        new CloseTooltipsPatch().Enable();
        new CloseAllWindowsPatch().Enable();
        new DocumentLimitsTextPatch().Enable();
        new SelectUnlockedDocumentsPatch().Enable();
        new DocumentRowCountPatch().Enable();
        new ExchangeWindowPatch().Enable();
        new HandoverWindowPatch().Enable();
        new RaidDocumentsPatch().Enable();
        new RewardRequirementsShowPatch().Enable();
        new RewardClaimedStatePatch().Enable();
        new RewardWindowFadeInPatch().Enable();
        new RewardWindowStopPatch().Enable();
        new NewStyleSoundPatch().Enable();
        new DisabledButtonHoverPatch().Enable();
        new DisabledButtonClickPatch().Enable();

        SeasonSlot.Init(logger);
        new SeasonSlotPatch().Enable();

        new MatchmakerBannerLayoutPatch().Enable();
        new ReconnectionBannerLayoutPatch().Enable();
        BannerSides.Init();
        new BannerSidePatch().Enable();
        new KeyBindingBannerPatch().Enable();
        new FirstBannerPatch().Enable();
        ModeVideo.Init(logger);
        new GameModeSwitchPatch().Enable();
        new ModeLoadingShowPatch().Enable();
        new ModeLoadingCompletePatch().Enable();

        ScreenFixes.Enable();

        MenuBackgrounds.Init(logger);
        new StreamingVideoPathPatch().Enable();
        new SetEnvironmentPatch().Enable();
        new BackgroundAudioPatch().Enable();
        new UnheardBackgroundPatch().Enable();
    }
}
