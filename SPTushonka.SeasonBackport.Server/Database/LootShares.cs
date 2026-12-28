using System.Text.Json.Serialization;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;

namespace SPTushonka.SeasonBackport.Server.Database;

public sealed record ContainerLootShares
{
    [JsonPropertyName("shares")]
    public required Dictionary<MongoId, Dictionary<MongoId, double>> Shares { get; init; }

    [JsonPropertyName("pools")]
    public required Dictionary<MongoId, StaticLootDetails> Pools { get; init; }

    [JsonPropertyName("ammo")]
    public required Dictionary<string, List<StaticAmmoDetails>> Ammo { get; init; }
}

public sealed record ContainerType
{
    [JsonPropertyName("containers")]
    public required HashSet<string> Containers { get; init; }

    [JsonPropertyName("loot")]
    public required StaticLootDetails Loot { get; init; }
}

public sealed record LooseItemShare
{
    [JsonPropertyName("share")]
    public required double Share { get; init; }

    [JsonPropertyName("items")]
    public required List<SptLootItem> Items { get; init; }
}
