using EFT.InputSystem;
using EFT.UI.Seasons;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using Nodes = Il2CppSystem.Collections.Generic.List<EFT.InputSystem.InputNode>;

namespace EFT.UI;

internal sealed class SeasonsHubView
{
    private const string Prefix = "|SeasonsHubView.";

    public SeasonsHubView(SeasonsHubScreen screen)
    {
        BackButton = screen._backButton;
        TabBattlePass = screen._tabBattlePass;
        TabAboutSeason = screen._tabAboutSeason;
        TabLeagues = screen._tabLeagues;
        AboutSeasonTab = screen._aboutSeasonTab;
        LeaguesTab = screen._leaguesTab;
        BattlePassTab = screen._battlePassTab;
        Children = screen._children;
    }

    public SeasonsHubView(PrefabLinks links)
    {
        BackButton = links.Find<DefaultUIButton>(Prefix + "_backButton");
        TabBattlePass = links.Find<Tab>(Prefix + "_tabBattlePass");
        TabAboutSeason = links.Find<Tab>(Prefix + "_tabAboutSeason");
        TabLeagues = links.Find<Tab>(Prefix + "_tabLeagues");
        AboutSeasonTab = links.Find<SeasonsAboutTab>(Prefix + "_aboutSeasonTab");
        LeaguesTab = links.Find<SeasonsLeaguesTab>(Prefix + "_leaguesTab");
        BattlePassTab = links.Find<BattlePassPanel>(Prefix + "_battlePassTab");

        Children = new Nodes();
        for (var i = 0; i < 3; i++)
        {
            Children.Add(links.Find<InputNode>($"{Prefix}_children[{i}]"));
        }
    }

    public DefaultUIButton BackButton { get; }

    public Tab TabBattlePass { get; }

    public Tab TabAboutSeason { get; }

    public Tab TabLeagues { get; }

    public SeasonsAboutTab AboutSeasonTab { get; }

    public SeasonsLeaguesTab LeaguesTab { get; }

    public BattlePassPanel BattlePassTab { get; }

    public Nodes Children { get; }
}
