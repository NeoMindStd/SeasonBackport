using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Server;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.Preload + 3)]
public sealed class LootSharesLoader(LocationTable locationTable, SeasonalEventService seasonalEventService, ModDatabase database) : IOnLoad
{
    // The loot files of this map already hold the 1.4 items
    private const string EndOfLine = "end_of_line";

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var containers = database.Load<ContainerLootShares>("templates/containerLoot.json");
        var christmas = database.Load<Dictionary<MongoId, Dictionary<MongoId, double>>>("templates/christmasContainerLoot.json");
        foreach (var (name, location) in locationTable.GetDictionary())
        {
            if (name == EndOfLine)
            {
                continue;
            }

            location.StaticLoot?.AddTransformer(loot => AddToContainers(loot, containers));
            foreach (var (caliber, rounds) in containers.Ammo)
            {
                if (location.StaticAmmo?.ContainsKey(caliber) == true)
                {
                    location.StaticAmmo[caliber] = rounds;
                }
            }
        }

        foreach (var folder in Directory.EnumerateDirectories(Path.Combine(database.DatabaseFolder, "locations")))
        {
            var name = Path.GetFileName(folder);
            var location = locationTable.GetLocation(name);
            if (File.Exists(Path.Combine(folder, "looseLootShares.json")))
            {
                location?.LooseLoot?.AddTransformer(loot =>
                    AddToSpots(loot, database.Load<Dictionary<string, List<LooseItemShare>>>($"locations/{name}/looseLootShares.json"))
                );
            }

            if (File.Exists(Path.Combine(folder, "christmasShares.json")))
            {
                location?.LooseLoot?.AddTransformer(loot =>
                    seasonalEventService.ChristmasEventEnabled()
                        ? AddChristmasItems(
                            loot,
                            database.Load<Dictionary<string, List<LooseItemShare>>>($"locations/{name}/christmasShares.json")
                        )
                        : loot
                );
            }

            if (File.Exists(Path.Combine(folder, "containerTypes.json")))
            {
                var types = database.Load<Dictionary<MongoId, ContainerType>>($"locations/{name}/containerTypes.json");
                location?.StaticContainers?.AddTransformer(details => ChangeTypes(details, types));
                location?.StaticLoot?.AddTransformer(loot => AddTypes(loot, types));
            }
        }

        // The Christmas items also go into the container types added above
        foreach (var location in locationTable.GetDictionary().Values)
        {
            location.StaticLoot?.AddTransformer(loot => seasonalEventService.ChristmasEventEnabled() ? AddShares(loot, christmas) : loot);
        }

        return Task.CompletedTask;
    }

    private static Dictionary<MongoId, StaticLootDetails>? AddToContainers(
        Dictionary<MongoId, StaticLootDetails>? loot,
        ContainerLootShares added
    )
    {
        if (loot is null)
        {
            return null;
        }

        foreach (var (container, pool) in added.Pools)
        {
            if (loot.ContainsKey(container))
            {
                loot[container] = pool with { };
            }
        }

        return AddShares(loot, added.Shares);
    }

    private static Dictionary<MongoId, StaticLootDetails>? AddShares(
        Dictionary<MongoId, StaticLootDetails>? loot,
        Dictionary<MongoId, Dictionary<MongoId, double>> added
    )
    {
        foreach (var (container, shares) in added)
        {
            if (loot?.TryGetValue(container, out var details) != true || details is null)
            {
                continue;
            }

            List<ItemDistribution> items = [.. details.ItemDistribution];
            HashSet<MongoId> known = [];
            double total = 0;
            foreach (var item in items)
            {
                known.Add(item.Tpl);
                total += item.RelativeProbability ?? 0;
            }

            double newShares = 0;
            foreach (var (item, share) in shares)
            {
                newShares += known.Contains(item) ? 0 : share;
            }

            foreach (var (item, share) in shares)
            {
                if (!known.Contains(item))
                {
                    items.Add(new ItemDistribution { Tpl = item, RelativeProbability = (float)GetWeight(total, share, newShares) });
                }
            }

            details.ItemDistribution = items;
        }

        return loot;
    }

    private static StaticContainerDetails? ChangeTypes(StaticContainerDetails? details, Dictionary<MongoId, ContainerType> types)
    {
        foreach (var container in details?.StaticContainers ?? [])
        {
            foreach (var (type, changed) in types)
            {
                if (container.Template is not null && changed.Containers.Contains(container.Template.Id))
                {
                    container.Template.Items.First().Template = type;
                }
            }
        }

        return details;
    }

    private static Dictionary<MongoId, StaticLootDetails>? AddTypes(
        Dictionary<MongoId, StaticLootDetails>? loot,
        Dictionary<MongoId, ContainerType> types
    )
    {
        foreach (var (type, changed) in types)
        {
            loot?.TryAdd(type, changed.Loot with { });
        }

        return loot;
    }

    // Christmas items lie there on top of the normal loot, so a spot has to spawn more often or it loses other items
    private static LooseLoot? AddChristmasItems(LooseLoot? loot, Dictionary<string, List<LooseItemShare>> added)
    {
        if (loot?.Spawnpoints is null || loot.SpawnpointCount is null)
        {
            return loot;
        }

        foreach (var spawnpoint in loot.Spawnpoints)
        {
            if (spawnpoint.Template is null || !added.TryGetValue(spawnpoint.Template.Id, out var shares))
            {
                continue;
            }

            double newShares = 0;
            foreach (var share in shares)
            {
                newShares += share.Share;
            }

            var chance = spawnpoint.Probability ?? 0;
            var raisedChance = Math.Min(1, chance / (1 - newShares));
            spawnpoint.Probability = raisedChance;
            loot.SpawnpointCount.Mean += raisedChance - chance;
        }

        return AddToSpots(loot, added);
    }

    private static LooseLoot? AddToSpots(LooseLoot? loot, Dictionary<string, List<LooseItemShare>> added)
    {
        foreach (var spawnpoint in loot?.Spawnpoints ?? [])
        {
            if (
                spawnpoint.Template is null
                || spawnpoint.ItemDistribution is null
                || !added.TryGetValue(spawnpoint.Template.Id, out var shares)
            )
            {
                continue;
            }

            double total = 0;
            foreach (var item in spawnpoint.ItemDistribution)
            {
                total += item.RelativeProbability ?? 0;
            }

            double newShares = 0;
            foreach (var share in shares)
            {
                newShares += share.Share;
            }

            List<SptLootItem> items = [.. spawnpoint.Template.Items];
            List<LooseLootItemDistribution> distribution = [.. spawnpoint.ItemDistribution];
            foreach (var share in shares)
            {
                var key = share.Items[0].Id.ToString();
                share.Items[0].ComposedKey = key;
                items.AddRange(share.Items);
                distribution.Add(
                    new LooseLootItemDistribution
                    {
                        ComposedKey = new ComposedKey { Key = key },
                        RelativeProbability = GetWeight(total, share.Share, newShares),
                    }
                );
            }

            spawnpoint.Template.Items = items;
            spawnpoint.ItemDistribution = distribution;
        }

        return loot;
    }

    // A share counts the added items too, so the weight has to come out right after all of them are in the pool
    private static double GetWeight(double total, double share, double allShares)
    {
        return total * share / (1 - allShares);
    }
}
