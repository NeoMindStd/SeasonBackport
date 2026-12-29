using System;
using EFT.UI;
using EFT.UI.Seasons;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class PassHub
{
    private static SeasonsHubScreen _screen;
    private static SeasonsHubScreen.SeasonsHubScreenController _controller;
    private static HubRoot _firstRoot;
    private static HubRoot _secondRoot;
    private static HubRoot _root;

    public static void Prepare(SeasonsHubScreen screen, SeasonsHubScreen.SeasonsHubScreenController controller)
    {
        if (_screen != screen)
        {
            Build(screen);
        }

        _controller = controller;
        var id = controller.BattlePassController.GetFirst()?.Id.ToString();
        SetRoot(BattlePassCatalog.Get(id).HubView == null ? _firstRoot : GetSecondRoot());

        var current = !SeasonPasses.Storage.TryGet(id, out var info) || info.IsCurrent;
        _root.Attach(screen, current);
        if (!current || !_root.HasSeasonTabs)
        {
            controller.InitialTab = SeasonsHubScreen.EHubTab.BattlePass;
        }
    }

    public static bool IsFirstTab(Tab tab)
    {
        return _root != null && _root.View.TabBattlePass.Pointer == tab.Pointer;
    }

    public static void Clear()
    {
        _screen = null;
        _controller = null;
        _firstRoot = null;
        _secondRoot = null;
        _root = null;
    }

    private static void Build(SeasonsHubScreen screen)
    {
        _screen = screen;
        AccentStyle.Add();
        _firstRoot = HubRoot.FromScreen(screen);
        _secondRoot = null;
        _root = _firstRoot;
        Listen(_firstRoot);
    }

    private static HubRoot GetSecondRoot()
    {
        if (_secondRoot == null)
        {
            _secondRoot = HubRoot.FromBundle(_screen.transform);
            Listen(_secondRoot);
        }

        return _secondRoot;
    }

    private static void SetRoot(HubRoot root)
    {
        if (_root != root)
        {
            _root.SetActive(false);
            _root = root;
            root.SetActive(true);
        }
    }

    private static void Listen(HubRoot root)
    {
        root.ListButton.onClick.AddListener(new Action(ShowBattlePassList));
    }

    private static void ShowBattlePassList()
    {
        SeasonScreens.ShowBattlePassList(_controller.Session, _controller.SeasonalRewardController);
    }
}
