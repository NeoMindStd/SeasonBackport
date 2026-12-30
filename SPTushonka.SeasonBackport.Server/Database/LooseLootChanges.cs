using System.Text.Json.Serialization;
using SPTarkov.Server.Core.Models.Eft.Common;

namespace SPTushonka.SeasonBackport.Server.Database;

public sealed record LooseLootChanges
{
    [JsonPropertyName("removed")]
    public HashSet<string> Removed { get; init; } = [];

    [JsonPropertyName("moved")]
    public Dictionary<string, MovedLoot> Moved { get; init; } = [];
}

public sealed record MovedLoot
{
    public required Vector3 Position { get; init; }

    public required Vector3 Rotation { get; init; }
}
