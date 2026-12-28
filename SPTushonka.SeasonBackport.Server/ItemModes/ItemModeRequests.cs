using System.Text.Json.Serialization;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Inventory;

namespace SPTushonka.SeasonBackport.Server.ItemModes;

public abstract record ItemModeRequest : InventoryBaseActionRequestData
{
    [JsonPropertyName("item")]
    public MongoId? Item { get; set; }
}

public sealed record SetFireModeRequest : ItemModeRequest
{
    [JsonPropertyName("FireMode")]
    public string? FireMode { get; set; }
}

public sealed record SetSightModeRequest : ItemModeRequest
{
    [JsonPropertyName("ScopeIndex")]
    public int ScopeIndex { get; set; }

    [JsonPropertyName("Mode")]
    public int Mode { get; set; }
}

public sealed record SetLightStateRequest : ItemModeRequest
{
    [JsonPropertyName("IsActive")]
    public bool IsActive { get; set; }

    [JsonPropertyName("SelectedMode")]
    public int SelectedMode { get; set; }
}
