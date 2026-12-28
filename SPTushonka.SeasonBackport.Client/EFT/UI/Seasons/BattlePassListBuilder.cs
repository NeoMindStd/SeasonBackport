using System.Collections.Generic;
using EFT.SeasonBP;

namespace EFT.UI.Seasons;

internal static class BattlePassListBuilder
{
    private const string ViewedIdsPrefsKey = "UI/BattlePass/List/ViewedIds";
    private const char ViewedIdsSeparator = ';';

    public static List<BattlePassListCardData> Build(BattlePassStorage storage, BattlePassController controller)
    {
        List<BattlePassListCardData> cards = [];
        var viewed = LoadViewedIds();
        foreach (var info in storage.BattlePasses)
        {
            var loaded = TryGetLoadedBattlePass(controller, info.Id, out var pass);
            cards.Add(
                new BattlePassListCardData
                {
                    Id = info.Id,
                    Completed = loaded ? GetCompletedRewardsCount(pass) : info.Completed,
                    Total = loaded ? GetTotalRewardsCount(pass) : info.Total,
                    IsSelected = info.Id == storage.SelectedId,
                    IsNew = info.IsCurrent && !viewed.Contains(info.Id),
                }
            );
        }

        return cards;
    }

    public static void MarkAsViewed(List<BattlePassListCardData> cards)
    {
        var viewed = LoadViewedIds();
        var changed = false;
        foreach (var card in cards)
        {
            if (card.IsNew)
            {
                changed |= viewed.Add(card.Id);
            }
        }

        if (changed)
        {
            PrefsUtils.SetStringForProfile(ViewedIdsPrefsKey, string.Join(ViewedIdsSeparator, viewed));
        }
    }

    private static bool TryGetLoadedBattlePass(BattlePassController controller, string id, out BattlePass battlePass)
    {
        foreach (var pass in controller._battlePasses)
        {
            if (pass.Id.ToString() == id)
            {
                battlePass = pass;
                return true;
            }
        }

        battlePass = null;
        return false;
    }

    private static int GetCompletedRewardsCount(BattlePass pass)
    {
        var count = 0;
        foreach (var page in pass._pages)
        {
            count += page.RewardsClaimed;
        }

        return count;
    }

    private static int GetTotalRewardsCount(BattlePass pass)
    {
        var count = 0;
        foreach (var page in pass._pages)
        {
            count += page.RewardCount;
        }

        return count;
    }

    private static HashSet<string> LoadViewedIds()
    {
        var saved = PrefsUtils.GetStringForProfile(ViewedIdsPrefsKey, string.Empty);
        return string.IsNullOrEmpty(saved) ? [] : [.. saved.Split(ViewedIdsSeparator)];
    }
}
