using System;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EFT.AmmoEffectsSystem;

public sealed class AmmoEffectPropertyConverter : JsonConverter<AmmoEffectProperty>
{
    public override AmmoEffectProperty Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        var json = JsonElement.ParseValue(ref reader);
        var kind = json.TryGetProperty("Type", out var typeName) ? typeName.ToString() : null;
        if (!Enum.TryParse<AmmoEffectPropertyType>(kind, true, out var type))
        {
            throw new JsonException($"Unknown ammo effect property type '{kind}'.");
        }

        AmmoEffectProperty property = type switch
        {
            AmmoEffectPropertyType.Int => new IntAmmoEffectProperty(),
            AmmoEffectPropertyType.Float => new FloatAmmoEffectProperty(),
            AmmoEffectPropertyType.String => new StringAmmoEffectProperty(),
            AmmoEffectPropertyType.Bool => new BoolAmmoEffectProperty(),
            AmmoEffectPropertyType.AnimationCurve => new CurveAmmoEffectProperty(),
            _ => throw new JsonException($"Ammo effect property type '{type}' is not supported."),
        };
        property.Key = json.TryGetProperty("Key", out var key) ? key.GetString() ?? string.Empty : string.Empty;
        if (json.TryGetProperty("Value", out var value))
        {
            ReadValue(value, property, options);
        }

        return property;
    }

    public override void Write(Utf8JsonWriter writer, AmmoEffectProperty value, JsonSerializerOptions options)
    {
        throw new NotSupportedException();
    }

    private static void ReadValue(JsonElement value, AmmoEffectProperty property, JsonSerializerOptions options)
    {
        if (value.ValueKind == JsonValueKind.Null)
        {
            return;
        }

        switch (property)
        {
            case IntAmmoEffectProperty integer:
                integer.Value = value.GetInt32();
                break;
            case FloatAmmoEffectProperty number:
                number.Value = value.GetSingle();
                break;
            case StringAmmoEffectProperty text:
                text.Value = value.ToString();
                break;
            case BoolAmmoEffectProperty flag:
                flag.Value = value.ValueKind == JsonValueKind.True;
                break;
            case CurveAmmoEffectProperty curve:
                curve.Value = value.Deserialize<AmmoEffectCurve>(options) ?? new AmmoEffectCurve();
                break;
        }
    }
}
