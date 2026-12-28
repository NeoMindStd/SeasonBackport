using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.BattlePass;
using SPTarkov.Server.Core.Models.Eft.Seasons;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTushonka.SeasonBackport.Server.Database;

namespace SPTushonka.SeasonBackport.Server.Screens;

[Injectable(TypePriority = OnLoadOrder.Preload + 1000)]
public sealed class SeasonPassLoader(
    TemplateTable templateTable,
    SeasonTable seasonTable,
    ModDatabase database,
    PerksReader perksReader,
    ISptLogger<SeasonPassLoader> logger
) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var added = database.Load<BattlePassActiveResponse>("season/battlePass.json");
        var passes = seasonTable.BattlePass.BattlePasses;
        foreach (var pass in added.BattlePasses)
        {
            if (!passes.Exists(known => known.Id == pass.Id))
            {
                HideMissingRewards(pass);
                passes.Add(pass);
            }
        }

        seasonTable.Active.Season = database.Load<SeasonActiveResponse>("season/active.json").Season;
        var perks = perksReader.Load();
        seasonTable.Perks.Common = perks.Common;
        seasonTable.Perks.Personal = perks.Personal;
        return Task.CompletedTask;
    }

    private void HideMissingRewards(BattlePass pass)
    {
        var hidden = new List<MongoId>();
        foreach (var page in pass.Pages)
        {
            foreach (var reward in page.Rewards)
            {
                if (!IsInstalled(reward))
                {
                    hidden.Add(reward.Id);
                }
            }

            page.Rewards.RemoveAll(reward => hidden.Contains(reward.Id));
        }

        if (hidden.Count == 0)
        {
            return;
        }

        pass.Pages.RemoveAll(page => page.Rewards.Count == 0);
        LowerRequirements(pass);
        logger.Warning(
            $"Battle pass {pass.Id}: {hidden.Count} rewards are hidden because their content is not installed: {string.Join(", ", hidden)}"
        );
    }

    private bool IsInstalled(BattlePassPageReward pageReward)
    {
        foreach (var reward in pageReward.Rewards)
        {
            if (reward.Type == RewardType.CustomizationDirect && !templateTable.Customization.ContainsKey(new MongoId(reward.Target)))
            {
                return false;
            }

            foreach (var item in reward.Items ?? [])
            {
                if (!templateTable.Items.ContainsKey(item.Template))
                {
                    return false;
                }
            }
        }

        return true;
    }

    // A page opens after this many claimed rewards of the page before it
    private static void LowerRequirements(BattlePass pass)
    {
        for (var i = 0; i < pass.Pages.Count; i++)
        {
            var available = i == 0 ? 0 : pass.Pages[i - 1].Rewards.Count;
            pass.Pages[i].PrevPageItemsRequirement = Math.Min(pass.Pages[i].PrevPageItemsRequirement, available);
        }
    }
}
