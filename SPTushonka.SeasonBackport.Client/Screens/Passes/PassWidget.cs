using System;
using EFT;
using EFT.SeasonalRewards;
using EFT.UI;
using EFT.UI.Seasons;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class PassWidget
{
    private static MenuScreen _screen;
    private static SeasonWidget _firstWidget;
    private static SeasonWidget _secondWidget;
    private static Image _secondFill;
    private static bool _currentSeason;

    public static void Prepare(MenuScreen screen)
    {
        if (_screen != screen)
        {
            _screen = screen;
            _firstWidget = screen._seasonWidget;
            _secondWidget = null;
        }

        var id = SeasonWidgetRouter.GetSelectedBattlePassId(SeasonPasses.Storage);
        _currentSeason = !SeasonPasses.Storage.TryGet(id, out var info) || info.IsCurrent;

        var widget = BattlePassCatalog.Get(id).MenuWidget == null ? _firstWidget : GetSecondWidget();
        if (screen._seasonWidget != widget)
        {
            screen._seasonWidget.gameObject.SetActive(false);
            screen._seasonWidget = widget;
        }
    }

    // The menu leaves the widget out when the profile has no pass
    public static void ShowWithoutPass(MenuScreen screen, Profile profile, SeasonalRewardController rewards)
    {
        if (
            profile.BattlePass._battlePasses.Count > 0
            || SeasonPasses.Storage.BattlePasses.Count == 0
            || screen._reconnectAvailable
            || InGameStatus.InRaid
        )
        {
            return;
        }

        var widget = screen._seasonWidget;
        var data = SeasonWidgetData.From(profile, rewards);
        if (SeasonPasses.Storage.TryGet(SeasonWidgetRouter.GetSelectedBattlePassId(SeasonPasses.Storage), out var info))
        {
            data = new SeasonWidgetData(info.Completed, info.Total, data.AvailableSeasonalRewards);
        }

        widget.Show(data);
        screen.UI.SubscribeEvent(widget.OnClick, new Action(screen.HandleSeasonWidgetClick));
    }

    public static void Fill(SeasonWidget widget)
    {
        if (_screen == null || widget != _screen._seasonWidget)
        {
            return;
        }

        var data = widget._data;
        if (!_currentSeason)
        {
            data = new SeasonWidgetData(data.BattlePassCompleted, data.BattlePassTotal, 0);
            widget._data = data;
            widget._endTimestamp = 0;
        }

        if (widget == _secondWidget)
        {
            _secondFill.fillAmount = data.BattlePassTotal > 0 ? (float)data.BattlePassCompleted / data.BattlePassTotal : 0f;
        }
    }

    private static SeasonWidget GetSecondWidget()
    {
        if (_secondWidget != null)
        {
            return _secondWidget;
        }

        var root = PassAssets.SeasonTwoHub.Create("SeasonTwoWidget", _firstWidget.transform.parent);
        root.transform.SetSiblingIndex(_firstWidget.transform.GetSiblingIndex() + 1);
        root.transform.localPosition = _firstWidget.transform.localPosition;
        _secondWidget = root.GetComponent<SeasonWidget>();
        PassSounds.ApplyWidget(_secondWidget);
        _secondFill = root.GetComponent<PrefabLinks>().Find<Image>("|SeasonWidget._battlePassProgressFill");
        return _secondWidget;
    }
}
