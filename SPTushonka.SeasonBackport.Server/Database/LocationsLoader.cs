using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Services.Server;
using SPTarkov.Server.Core.Utils;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.Preload + 1)]
public sealed class LocationsLoader(
    ImporterUtil importerUtil,
    LocationTable locationTable,
    LocationConfig locationConfig,
    SeasonalEventService seasonalEventService,
    ModDatabase database,
    ISptLogger<LocationsLoader> logger
) : IOnLoad
{
    private const string EndOfLine = "end_of_line";

    public async Task OnLoadAsync(CancellationToken cancellationToken)
    {
        foreach (var folder in Directory.EnumerateDirectories(Path.Combine(database.DatabaseFolder, "locations")))
        {
            var name = Path.GetFileName(folder);
            if (name == EndOfLine)
            {
                locationTable.GetDictionary()[EndOfLine] = await importerUtil.LoadRecursiveAsync<Location>(
                    folder,
                    cancellationToken: cancellationToken
                );
                continue;
            }

            if (locationTable.GetLocation(name) is not Location known)
            {
                continue;
            }

            if (File.Exists(Path.Combine(folder, "base.json")))
            {
                var added = database.Load<LocationAddition>($"locations/{name}/base.json");
                Extend(known.Base, added);
                ChangeSpawnPoints(name, known.Base, added);
                ChangeSecretExits(name, known.Base, added);
                ChangeHostility(known.Base, added);
                ChangeItemLimits(known.Base, added);
            }

            if (File.Exists(Path.Combine(folder, "looseLootChanges.json")))
            {
                known.LooseLoot?.AddTransformer(loot =>
                    ChangeLoot(loot, database.Load<LooseLootChanges>($"locations/{name}/looseLootChanges.json"))
                );
            }

            if (File.Exists(Path.Combine(folder, "looseLoot.json")))
            {
                known.LooseLoot?.AddTransformer(loot => AddLoot(loot, database.Load<LooseLoot>($"locations/{name}/looseLoot.json")));
            }

            if (File.Exists(Path.Combine(folder, "christmasLoot.json")))
            {
                known.LooseLoot?.AddTransformer(loot =>
                    seasonalEventService.ChristmasEventEnabled()
                        ? AddLoot(loot, database.Load<LooseLoot>($"locations/{name}/christmasLoot.json"))
                        : loot
                );
            }
        }

        locationConfig.ContainerRandomisationSettings.Maps[EndOfLine] = true;
    }

    private static LooseLoot? ChangeLoot(LooseLoot? known, LooseLootChanges changes)
    {
        if (known?.Spawnpoints is null || known.SpawnpointCount is null)
        {
            return known;
        }

        List<Spawnpoint> kept = [];
        foreach (var spawnpoint in known.Spawnpoints)
        {
            var place = spawnpoint.LocationId ?? "";
            if (changes.Removed.Contains(place))
            {
                known.SpawnpointCount.Mean -= spawnpoint.Probability ?? 0;
                continue;
            }

            if (spawnpoint.Template is not null && changes.Moved.TryGetValue(place, out var moved))
            {
                spawnpoint.Template.Position = moved.Position;
                spawnpoint.Template.Rotation = moved.Rotation;
            }

            kept.Add(spawnpoint);
        }

        known.Spawnpoints = kept;
        return known;
    }

    private static LooseLoot? AddLoot(LooseLoot? known, LooseLoot added)
    {
        if (known?.Spawnpoints is null || known.SpawnpointCount is null || added.Spawnpoints is null)
        {
            return known;
        }

        List<Spawnpoint> forced = [.. added.SpawnpointsForced ?? []];
        List<Spawnpoint> spawnpoints = [.. added.Spawnpoints, .. forced];
        known.Spawnpoints = [.. known.Spawnpoints, .. added.Spawnpoints];
        known.SpawnpointsForced = [.. known.SpawnpointsForced ?? [], .. forced];
        // The count covers all loose loot, so without this the added items would replace others
        foreach (var spawnpoint in spawnpoints)
        {
            known.SpawnpointCount.Mean += spawnpoint.Probability ?? 0;
        }

        return known;
    }

    private void ChangeSpawnPoints(string location, LocationBase known, LocationAddition added)
    {
        if (added.SpawnPoints.Count == 0 && added.AddedSpawnPoints.Count == 0)
        {
            return;
        }

        List<SpawnPointParam> points = [.. known.SpawnPointParams, .. added.AddedSpawnPoints];
        foreach (var change in added.SpawnPoints)
        {
            var point = points.Find(p => p.Id == change.Id);
            if (point is null)
            {
                logger.Warning($"Spawn point {change.Id} does not exist on {location}, its change is skipped");
                continue;
            }

            // 1.4 left these points to soldiers the mod does not have
            if (change.Categories?.Count == 0)
            {
                points.Remove(point);
                continue;
            }

            point.Position = change.Position ?? point.Position;
            point.Rotation = change.Rotation ?? point.Rotation;
            point.Categories = change.Categories ?? point.Categories;
        }

        known.SpawnPointParams = points;
    }

    private void ChangeSecretExits(string location, LocationBase known, LocationAddition added)
    {
        foreach (var change in added.SecretExits)
        {
            var exit = known.SecretExits?.Find(e => e.Id == change.Id);
            if (exit is null)
            {
                logger.Warning($"Secret exit {change.Id} does not exist on {location}, its change is skipped");
                continue;
            }

            exit.Name = change.Name;
        }
    }

    private static void ChangeHostility(LocationBase known, LocationAddition added)
    {
        if (added.Hostility.Count == 0)
        {
            return;
        }

        List<AdditionalHostilitySettings> settings = [.. known.BotLocationModifier.AdditionalHostilitySettings ?? []];
        foreach (var addition in added.Hostility)
        {
            var role = settings.Find(s => s.BotRole == addition.BotRole);
            if (role is null)
            {
                settings.Add(addition);
                continue;
            }

            role.AlwaysEnemies = [.. role.AlwaysEnemies ?? [], .. addition.AlwaysEnemies ?? []];
            role.AlwaysFriends = [.. role.AlwaysFriends ?? [], .. addition.AlwaysFriends ?? []];
            role.Neutral = [.. role.Neutral ?? [], .. addition.Neutral ?? []];
            role.Warn = [.. role.Warn ?? [], .. addition.Warn ?? []];
        }

        known.BotLocationModifier.AdditionalHostilitySettings = settings;
    }

    private static void ChangeItemLimits(LocationBase known, LocationAddition added)
    {
        if (added.ItemLimits.Count == 0)
        {
            return;
        }

        List<MaxItemCountInLocation> limits = [.. known.MaxItemCountInLocation ?? []];
        foreach (var addition in added.ItemLimits)
        {
            limits.RemoveAll(l => l.TemplateId == addition.TemplateId);
            limits.Add(addition);
        }

        known.MaxItemCountInLocation = limits;
    }

    private static void Extend(LocationBase known, LocationAddition added)
    {
        ExtraFields.AddMissing(known, added.Fields);
        ExtraFields.AddMissing(known.BotLocationModifier, added.BotModifier.Fields);
        known.Banners = added.Banners ?? known.Banners;
        known.Transits = [.. known.Transits ?? [], .. added.Transits];
        if (added.FixedTime is not null && known.FixedWeatherLocationConfig is not null)
        {
            known.FixedWeatherLocationConfig.TimeHour = added.FixedTime.TimeHour;
        }

        foreach (var addedExit in added.Exits)
        {
            foreach (var exit in known.Exits)
            {
                if (exit.Name == addedExit.Name)
                {
                    ExtraFields.AddMissing(exit, addedExit.Fields);
                    exit.Chance = addedExit.Chance ?? exit.Chance;
                    exit.ChancePVE = addedExit.ChancePVE ?? exit.ChancePVE;
                }
            }
        }
    }
}
