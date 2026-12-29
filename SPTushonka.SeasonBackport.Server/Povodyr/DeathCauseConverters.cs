using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Utils.Json;

namespace SPTushonka.SeasonBackport.Server.Povodyr;

[Injectable]
public sealed class DeathCauseConverters : IJsonConverterRegistrator
{
    public IEnumerable<JsonConverter> GetJsonConverters()
    {
        return [new DeathCauseConverter()];
    }
}

// The server has no names for these roles and refuses the raid end of a player they killed. It accepts their numbers
internal sealed class DeathCauseConverter : JsonConverter<DeathCause>
{
    private const string Role = "Role";

    private static readonly Dictionary<string, int> Roles = new()
    {
        ["bossPovadyr"] = 86,
        ["followerPovadyr"] = 87,
        ["followerPovadyrPhantom"] = 88,
        ["untarPatrolman"] = 89,
        ["untarSecurity"] = 90,
        ["untarSniper"] = 91,
        ["untarQRF"] = 92,
        ["EOLFollower"] = 93,
    };

    private JsonSerializerOptions? _options;

    public override DeathCause? Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var cause = JsonNode.Parse(ref reader)!;
        if (cause[Role] is JsonValue value && value.TryGetValue<string>(out var name) && Roles.TryGetValue(name, out var role))
        {
            cause[Role] = role;
        }

        return cause.Deserialize<DeathCause>(GetOptions(options));
    }

    public override void Write(Utf8JsonWriter writer, DeathCause value, JsonSerializerOptions options)
    {
        JsonSerializer.Serialize(writer, value, GetOptions(options));
    }

    private JsonSerializerOptions GetOptions(JsonSerializerOptions options)
    {
        if (_options is null)
        {
            var copy = new JsonSerializerOptions(options);
            copy.Converters.Remove(this);
            _options = copy;
        }

        return _options;
    }
}
