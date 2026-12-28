using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace EFT.AmmoEffectsSystem;

public sealed class AmmoEffectsJsonReader
{
    internal static JsonSerializerOptions Options { get; } =
        new(JsonSerializerDefaults.Web) { IncludeFields = true, Converters = { new JsonStringEnumConverter() } };

    public List<AmmoEffect> ReadAppliedEffects(string json)
    {
        return string.IsNullOrWhiteSpace(json) ? [] : ReadAppliedEffects(Parse(json));
    }

    public List<AmmoEffect> ReadAppliedEffects(JsonElement token)
    {
        switch (token.ValueKind)
        {
            case JsonValueKind.String:
                return ReadAppliedEffects(token.GetString());
            case JsonValueKind.Object:
                return ReadProps(token);
            case JsonValueKind.Array:
                break;
            default:
                return [];
        }

        List<AmmoEffect> effects = [];
        foreach (var item in token.EnumerateArray())
        {
            if (item.ValueKind == JsonValueKind.Object)
            {
                effects.AddRange(ReadProps(item));
            }
            else if (item.ValueKind == JsonValueKind.String && !string.IsNullOrEmpty(item.GetString()))
            {
                effects.Add(new AmmoEffect { EffectId = [item.GetString()] });
            }
        }

        return effects;
    }

    internal static JsonElement Parse(string json)
    {
        using var document = JsonDocument.Parse(json);
        return document.RootElement.Clone();
    }

    private static List<AmmoEffect> ReadEffectList(JsonElement token)
    {
        switch (token.ValueKind)
        {
            case JsonValueKind.Null:
                return [];
            case JsonValueKind.String:
                return string.IsNullOrWhiteSpace(token.GetString()) ? [] : ReadEffectList(Parse(token.GetString()));
            case JsonValueKind.Object:
                return ReadProps(token);
            case JsonValueKind.Array:
                break;
            default:
                throw new JsonException($"Expected a list of ammo effects, got '{token.ValueKind}'.");
        }

        List<AmmoEffect> effects = [];
        foreach (var item in token.EnumerateArray())
        {
            if (item.ValueKind == JsonValueKind.Object)
            {
                effects.Add(ReadEffect(item));
            }
        }

        return effects;
    }

    private static List<AmmoEffect> ReadProps(JsonElement token)
    {
        if (token.TryGetProperty("Templates", out var list) || token.TryGetProperty("Effects", out list))
        {
            return ReadEffectList(list);
        }

        if (token.TryGetProperty("EffectId", out _) || token.TryGetProperty("Data", out _))
        {
            return [ReadEffect(token)];
        }

        List<AmmoEffect> effects = [];
        ReadEffectMap(token, null, effects);
        return effects;
    }

    private static AmmoEffect ReadEffect(JsonElement token)
    {
        var effect = token.Deserialize<AmmoEffect>(Options);
        effect.Data ??= [];
        effect.EffectId ??= [];
        return effect;
    }

    private static void ReadEffectMap(JsonElement map, string preset, List<AmmoEffect> result)
    {
        foreach (var property in map.EnumerateObject())
        {
            var body = property.Value;
            var isObject = body.ValueKind == JsonValueKind.Object;
            var ownPreset = isObject ? PresetOf(body) : null;
            if (isObject && body.TryGetProperty("Effects", out var nested) && nested.ValueKind == JsonValueKind.Object)
            {
                ReadEffectMap(nested, ownPreset ?? property.Name, result);
                continue;
            }

            var effect = new AmmoEffect { EffectId = [property.Name], Preset = preset ?? ownPreset };
            var data = body;
            if (isObject)
            {
                if (body.TryGetProperty("Phases", out var phases) && phases.ValueKind != JsonValueKind.Null)
                {
                    effect.Phases = phases.Deserialize<EAmmoEffectPhase>(Options);
                }

                if (!body.TryGetProperty("Value", out data))
                {
                    body.TryGetProperty("Data", out data);
                }
            }

            if (data.ValueKind == JsonValueKind.Array)
            {
                effect.Data = data.Deserialize<List<AmmoEffectProperty>>(Options);
            }

            result.Add(effect);
        }
    }

    private static string PresetOf(JsonElement body)
    {
        return body.TryGetProperty("Preset", out var preset) && preset.ValueKind == JsonValueKind.String ? preset.GetString() : null;
    }
}
