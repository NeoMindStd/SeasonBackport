using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.Preload + 3)]
public sealed class LootSharesLoader(LocationTable locationTable, ModDatabase database) : IOnLoad
{
    // The loot files of this map already hold the 1.4 items
    private const string EndOfLine = "end_of_line";

    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var containers = database.Load<ContainerLootShares>("templates/containerLoot.json");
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

            if (File.Exists(Path.Combine(folder, "containerTypes.json")))
            {
                var types = database.Load<Dictionary<MongoId, ContainerType>>($"locations/{name}/containerTypes.json");
                location?.StaticContainers?.AddTransformer(details => ChangeTypes(details, types));
                location?.StaticLoot?.AddTransformer(loot => AddTypes(loot, types));
            }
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

        foreach (var (container, shares) in added.Shares)
        {
            if (!loot.TryGetValue(container, out var details))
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

            double added14 = 0;
            foreach (var (item, share) in shares)
            {
                added14 += known.Contains(item) ? 0 : share;
            }

            foreach (var (item, share) in shares)
            {
                if (!known.Contains(item))
                {
                    items.Add(new ItemDistribution { Tpl = item, RelativeProbability = (float)GetWeight(total, share, added14) });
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

            double added14 = 0;
            foreach (var share in shares)
            {
                added14 += share.Share;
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
                        RelativeProbability = GetWeight(total, share.Share, added14),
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
