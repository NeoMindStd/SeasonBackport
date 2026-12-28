using EFT.SeasonBP;

namespace EFT.UI.Seasons;

internal static class SeasonWidgetRouter
{
    public static ESeasonWidgetTarget GetTarget(IEftSession session)
    {
        return session?.Profile?.BattlePass?._battlePasses.Count > 0 ? ESeasonWidgetTarget.SeasonsHub : ESeasonWidgetTarget.BattlePassList;
    }

    public static string GetSelectedBattlePassId(BattlePassStorage storage)
    {
        if (storage == null)
        {
            return null;
        }

        if (storage.SelectedId != null)
        {
            return storage.SelectedId;
        }

        foreach (var info in storage.BattlePasses)
        {
            if (info.Status == EBattlePassStatus.Active)
            {
                return info.Id;
            }
        }

        return null;
    }
}
