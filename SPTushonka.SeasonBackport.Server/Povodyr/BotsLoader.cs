using System.Text.Json.Serialization;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Utils;
using SPTushonka.SeasonBackport.Server.Database;

namespace SPTushonka.SeasonBackport.Server.Povodyr;

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public sealed class BotsLoader(BotTable botTable, BotConfig botConfig, JsonUtil jsonUtil, ModDatabase database) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        foreach (var role in GetRoles(database, "types"))
        {
            botTable.Types[role] = database.Load<BotType>(System.IO.Path.Combine("bots", "types", $"{role}.json"));
        }

        var added = jsonUtil.Deserialize<BotConfigAdditions>(database.ReadConfig("bot.json"))!;
        botConfig.Bosses.AddRange(added.Bosses);
        AddMissing(botConfig.PresetBatch, added.PresetBatch);
        AddMissing(botConfig.Durability.BotDurabilities, added.Durability.BotDurabilities);
        AddMissing(botConfig.ItemSpawnLimits, added.ItemSpawnLimits);
        AddMissing(botConfig.GuaranteedLoot, added.GuaranteedLoot);
        AddMissing(botConfig.Equipment, added.Equipment);
        AddMissing(botConfig.CurrencyStackSize, added.CurrencyStackSize);
        return Task.CompletedTask;
    }

    internal static List<string> GetRoles(ModDatabase database, string folder)
    {
        List<string> roles = [];
        foreach (var file in Directory.EnumerateFiles(System.IO.Path.Combine(database.DatabaseFolder, "bots", folder), "*.json"))
        {
            roles.Add(System.IO.Path.GetFileNameWithoutExtension(file));
        }

        return roles;
    }

    private static void AddMissing<T>(Dictionary<string, T> known, Dictionary<string, T> added)
    {
        foreach (var (role, settings) in added)
        {
            known.TryAdd(role, settings);
        }
    }
}

public sealed record BotConfigAdditions
{
    [JsonPropertyName("bosses")]
    public required List<string> Bosses { get; init; }

    [JsonPropertyName("presetBatch")]
    public required Dictionary<string, int> PresetBatch { get; init; }

    [JsonPropertyName("durability")]
    public required BotDurabilityAdditions Durability { get; init; }

    [JsonPropertyName("itemSpawnLimits")]
    public required Dictionary<string, Dictionary<MongoId, double>> ItemSpawnLimits { get; init; }

    [JsonPropertyName("guaranteedLoot")]
    public required Dictionary<string, Dictionary<MongoId, double>> GuaranteedLoot { get; init; }

    [JsonPropertyName("equipment")]
    public required Dictionary<string, EquipmentFilters?> Equipment { get; init; }

    [JsonPropertyName("currencyStackSize")]
    public required Dictionary<string, Dictionary<string, Dictionary<string, double>>> CurrencyStackSize { get; init; }
}

public sealed record BotDurabilityAdditions
{
    [JsonPropertyName("botDurabilities")]
    public required Dictionary<string, DefaultDurability> BotDurabilities { get; init; }
}
