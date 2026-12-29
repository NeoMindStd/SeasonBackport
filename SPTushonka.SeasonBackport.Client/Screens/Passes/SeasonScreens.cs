using System;
using EFT;
using EFT.SeasonalRewards;
using EFT.UI;
using EFT.UI.Screens;
using EFT.UI.Seasons;
using Il2CppInterop.Runtime.Injection;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class SeasonScreens
{
    private static readonly Type[] Types =
    [
        typeof(SimpleTooltip_SeasonBattlePass),
        typeof(HoverTooltipAreaBattlepass),
        typeof(BattlePassListScreen),
        typeof(BattlePassListScreen.BattlePassListScreenController),
    ];

    private static BattlePassListScreen _list;

    // The bases of these classes may not start up before the game has loaded its settings
    public static void Register()
    {
        foreach (var type in Types)
        {
            if (!ClassInjector.IsTypeRegisteredInIl2Cpp(type))
            {
                ClassInjector.RegisterTypeInIl2Cpp(type);
            }
        }
    }

    public static void ShowBattlePassList(IEftSession session, SeasonalRewardControllerClient seasonalRewardController)
    {
        if (_list == null)
        {
            _list = BattlePassListScreen.Create(MonoBehaviourSingleton<MenuUI>.Instance.SeasonsHubScreen);
        }

        new BattlePassListScreen.BattlePassListScreenController(session, seasonalRewardController).ShowScreen(EScreenState.Queued);
    }

    public static void Clear()
    {
        _list = null;
    }
}
