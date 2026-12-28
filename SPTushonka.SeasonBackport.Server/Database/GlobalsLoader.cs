using System.Text.Json.Serialization;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public sealed class GlobalsLoader(GlobalTable globalTable, ModDatabase database) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var added = database.Load<GlobalAdditions>("globals.json");
        var configuration = globalTable.Configuration;

        ((List<BotPreset>)globalTable.BotPresets).AddRange(added.BotPresets);
        AddMissing(globalTable.ItemPresets, added.ItemPresets);
        AddMissing(configuration.Customization.Head, added.Configuration.Customization.Head);
        AddMissing(configuration.Customization.Body, added.Configuration.Customization.Body);
        AddMissing(configuration.Customization.Feet, added.Configuration.Customization.Feet);
        configuration.Customization.VoiceOptions =
        [
            .. configuration.Customization.VoiceOptions,
            .. added.Configuration.Customization.VoiceOptions,
        ];
        configuration.RestrictionsInRaid = [.. configuration.RestrictionsInRaid, .. added.Configuration.RestrictionsInRaid];
        AddMastering(configuration, added.Configuration.Mastering);
        ExtraFields.AddMissing(configuration, added.Configuration.NewFields);
        return Task.CompletedTask;
    }

    private static void AddMastering(GlobalConfig configuration, Mastering[] added)
    {
        foreach (var mastering in added)
        {
            var known = Array.Find(configuration.Mastering, candidate => candidate.Name == mastering.Name);
            if (known is null)
            {
                configuration.Mastering = [.. configuration.Mastering, mastering];
                continue;
            }

            known.Templates = [.. known.Templates, .. mastering.Templates];
        }
    }

    private static void AddMissing<TKey, TValue>(Dictionary<TKey, TValue> known, Dictionary<TKey, TValue> added)
        where TKey : notnull
    {
        foreach (var (key, value) in added)
        {
            known.TryAdd(key, value);
        }
    }
}

public sealed record GlobalAdditions
{
    [JsonPropertyName("config")]
    public required GlobalConfigAdditions Configuration { get; init; }

    [JsonPropertyName("bot_presets")]
    public required BotPreset[] BotPresets { get; init; }

    [JsonPropertyName("ItemPresets")]
    public required Dictionary<MongoId, Preset> ItemPresets { get; init; }
}

public sealed record GlobalConfigAdditions
{
    [JsonPropertyName("Customization")]
    public required Customization Customization { get; init; }

    [JsonPropertyName("Mastering")]
    public required Mastering[] Mastering { get; init; }

    [JsonPropertyName("RestrictionsInRaid")]
    public required RestrictionsInRaid[] RestrictionsInRaid { get; init; }

    [JsonExtensionData]
    public Dictionary<string, object> NewFields { get; init; } = [];
}
