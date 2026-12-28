using System.Text.Json.Serialization;
using SPTarkov.Server.Core.Models.Eft.Common;

namespace SPTushonka.SeasonBackport.Server.Database;

public sealed record LocationAddition
{
    [JsonPropertyName("BotLocationModifier")]
    public BotModifierAddition BotModifier { get; init; } = new();

    [JsonPropertyName("Banners")]
    public List<Banner>? Banners { get; init; }

    [JsonPropertyName("exits")]
    public List<ExitAddition> Exits { get; init; } = [];

    [JsonPropertyName("secretExits")]
    public List<SecretExitChange> SecretExits { get; init; } = [];

    [JsonPropertyName("transits")]
    public List<Transit> Transits { get; init; } = [];

    [JsonPropertyName("SpawnPointParams")]
    public List<SpawnPointChange> SpawnPoints { get; init; } = [];

    [JsonPropertyName("AddedSpawnPointParams")]
    public List<SpawnPointParam> AddedSpawnPoints { get; init; } = [];

    [JsonPropertyName("AdditionalHostilitySettings")]
    public List<AdditionalHostilitySettings> Hostility { get; init; } = [];

    [JsonPropertyName("maxItemCountInLocation")]
    public List<MaxItemCountInLocation> ItemLimits { get; init; } = [];

    [JsonPropertyName("FixedLocationWeatherSettings")]
    public FixedTimeChange? FixedTime { get; init; }

    [JsonExtensionData]
    public Dictionary<string, object> Fields { get; set; } = [];
}

public sealed record SpawnPointChange
{
    public required string Id { get; init; }

    public Vector3? Position { get; init; }

    public double? Rotation { get; init; }

    public List<string>? Categories { get; init; }
}

public sealed record SecretExitChange
{
    public required string Id { get; init; }

    public required string Name { get; init; }
}

public sealed record FixedTimeChange
{
    public required int TimeHour { get; init; }
}

public sealed record ExitAddition
{
    public required string Name { get; init; }

    public double? Chance { get; init; }

    public double? ChancePVE { get; init; }

    [JsonExtensionData]
    public Dictionary<string, object> Fields { get; set; } = [];
}

public sealed record BotModifierAddition
{
    [JsonExtensionData]
    public Dictionary<string, object> Fields { get; set; } = [];
}
