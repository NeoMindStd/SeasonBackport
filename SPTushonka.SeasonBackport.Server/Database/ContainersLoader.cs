using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public sealed class ContainersLoader(LocationTable locationTable, ModDatabase database) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        foreach (var folder in Directory.EnumerateDirectories(Path.Combine(database.DatabaseFolder, "locations")))
        {
            var name = Path.GetFileName(folder);
            if (name == "end_of_line" || !File.Exists(Path.Combine(folder, "staticContainers.json")))
            {
                continue;
            }

            var location = locationTable.GetLocation(name);
            var groups = database.Load<StaticContainer>($"locations/{name}/statics.json");
            Merge(location?.Statics?.ContainersGroups, groups.ContainersGroups);
            Merge(location?.Statics?.Containers, groups.Containers);

            var added = database.Load<StaticContainerDetails>($"locations/{name}/staticContainers.json");
            location?.StaticContainers?.AddTransformer(known => Extend(known, added));

            if (File.Exists(Path.Combine(folder, "staticLoot.json")))
            {
                var pools = database.Load<Dictionary<MongoId, StaticLootDetails>>($"locations/{name}/staticLoot.json");
                location?.StaticLoot?.AddTransformer(known => Extend(known, pools));
            }
        }

        return Task.CompletedTask;
    }

    private static void Merge<T>(Dictionary<string, T>? known, Dictionary<string, T>? changes)
    {
        if (known is null || changes is null)
        {
            return;
        }

        foreach (var (id, value) in changes)
        {
            known[id] = value;
        }
    }

    private static StaticContainerDetails? Extend(StaticContainerDetails? known, StaticContainerDetails added)
    {
        if (known is null)
        {
            return known;
        }

        List<StaticContainerData> containers = [.. known.StaticContainers];
        HashSet<string?> ids = [];
        foreach (var container in containers)
        {
            ids.Add(container.Template?.Id);
        }

        foreach (var container in added.StaticContainers)
        {
            // A chance of 0 marks a container that the season objects replace
            if (container.Probability == 0)
            {
                containers.RemoveAll(replaced => replaced.Template?.Id == container.Template?.Id);
            }
            else if (ids.Add(container.Template?.Id))
            {
                containers.Add(container);
            }
        }

        known.StaticContainers = containers;

        return known;
    }

    private static Dictionary<MongoId, StaticLootDetails>? Extend(
        Dictionary<MongoId, StaticLootDetails>? known,
        Dictionary<MongoId, StaticLootDetails> added
    )
    {
        foreach (var (template, loot) in added)
        {
            known?.TryAdd(template, loot with { });
        }

        return known;
    }
}
