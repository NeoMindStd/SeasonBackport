using System.Text.Json.Serialization;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public sealed class TradersLoader(ISptLogger<TradersLoader> logger, TradersTable tradersTable, ModDatabase database) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        foreach (var folder in Directory.EnumerateDirectories(System.IO.Path.Combine(database.DatabaseFolder, "traders")))
        {
            var id = System.IO.Path.GetFileName(folder);
            var trader = tradersTable.GetTrader(id);
            if (trader is null)
            {
                logger.Warning($"Trader {id} does not exist, its changes of patch 1.4 are skipped");
                continue;
            }

            if (File.Exists(System.IO.Path.Combine(folder, "assort.json")))
            {
                AddOffers(trader.Assort, database.Load<TraderAssort>($"traders/{id}/assort.json"));
            }

            if (File.Exists(System.IO.Path.Combine(folder, "questassort.json")))
            {
                AddQuestOffers(
                    trader.QuestAssort,
                    database.Load<Dictionary<string, Dictionary<MongoId, MongoId>>>($"traders/{id}/questassort.json")
                );
            }

            if (File.Exists(System.IO.Path.Combine(folder, "base.json")))
            {
                var added = database.Load<TraderBaseAdditions>($"traders/{id}/base.json");
                Extend(trader.Base.ItemsBuy, added.ItemsBuy);
                Extend(trader.Base.ItemsBuyProhibited, added.ItemsBuyProhibited);
            }
        }

        return Task.CompletedTask;
    }

    private static void AddOffers(TraderAssort known, TraderAssort added)
    {
        known.Items.AddRange(added.Items);
        foreach (var (offer, scheme) in added.BarterScheme)
        {
            known.BarterScheme.TryAdd(offer, scheme);
            known.LoyalLevelItems.TryAdd(offer, added.LoyalLevelItems[offer]);
        }
    }

    private static void AddQuestOffers(
        Dictionary<string, Dictionary<MongoId, MongoId>> known,
        Dictionary<string, Dictionary<MongoId, MongoId>> added
    )
    {
        foreach (var (status, offers) in added)
        {
            known.TryAdd(status, []);
            foreach (var (offer, quest) in offers)
            {
                known[status].TryAdd(offer, quest);
            }
        }
    }

    private static void Extend(ItemBuyData? known, ItemBuyData added)
    {
        known?.Category.UnionWith(added.Category);
        known?.IdList.UnionWith(added.IdList);
    }
}

public sealed record TraderBaseAdditions
{
    [JsonPropertyName("items_buy")]
    public required ItemBuyData ItemsBuy { get; init; }

    [JsonPropertyName("items_buy_prohibited")]
    public required ItemBuyData ItemsBuyProhibited { get; init; }
}
