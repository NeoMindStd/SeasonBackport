using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using UnityEngine;

namespace EFT.AmmoEffectsSystem.Rules;

public sealed class AmmoEffectsRulesConfigConverter : JsonConverter<AmmoEffectsRulesConfig>
{
    private delegate bool SubjectParser<TSubject>(string name, out TSubject subject);

    public override bool HandleNull => true;

    public override AmmoEffectsRulesConfig Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        return reader.TokenType == JsonTokenType.Null ? new AmmoEffectsRulesConfig() : Read(JsonElement.ParseValue(ref reader));
    }

    public override void Write(Utf8JsonWriter writer, AmmoEffectsRulesConfig value, JsonSerializerOptions options)
    {
        throw new NotSupportedException();
    }

    private static AmmoEffectsRulesConfig Read(JsonElement token)
    {
        var config = new AmmoEffectsRulesConfig();
        var groups = ToMap(token);
        if (groups.ValueKind == JsonValueKind.Undefined)
        {
            return config;
        }

        if (groups.ValueKind != JsonValueKind.Object)
        {
            Debug.LogWarning($"[AmmoEffects] GlobalAmmoEffectsRules: expected an object, got '{groups}'. Rules are skipped.");
            return config;
        }

        foreach (var group in groups.EnumerateObject())
        {
            if (IsGroup(group.Name, "World", "Everyone"))
            {
                config.World = ReadRules(group.Value, group.Name);
            }
            else if (IsGroup(group.Name, "Sides", "Side"))
            {
                ReadSubjects(group, config.Sides, TryParseSide);
            }
            else if (IsGroup(group.Name, "Roles", "Role"))
            {
                ReadSubjects(group, config.Roles, TryParseRole);
            }
            else if (IsGroup(group.Name, "Players", "Player"))
            {
                ReadPlayers(group, config.Players);
            }
            else
            {
                Debug.LogWarning($"[AmmoEffects] GlobalAmmoEffectsRules: unknown group '{group.Name}' skipped.");
            }
        }

        return config;
    }

    private static bool IsGroup(string name, string plural, string singular)
    {
        return string.Equals(name, plural, StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, singular, StringComparison.OrdinalIgnoreCase);
    }

    private static bool TryParseSide(string name, out EPlayerSide side)
    {
        return Enum.TryParse(name, true, out side) && Enum.IsDefined(side);
    }

    // The interop enum has no names for roles added at runtime
    private static bool TryParseRole(string name, out WildSpawnType role)
    {
        return Enum.TryParse(name, true, out role) && Enum.IsDefined(role) || EnumHelper<WildSpawnType>.TryGetValueByName(name, out role);
    }

    private static void ReadSubjects<TSubject>(
        JsonProperty group,
        Dictionary<TSubject, List<AmmoEffectRuleConfig>> result,
        SubjectParser<TSubject> tryParse
    )
    {
        var subjects = ToMap(group.Value);
        if (subjects.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        foreach (var entry in subjects.EnumerateObject())
        {
            if (tryParse(entry.Name, out var subject))
            {
                result[subject] = ReadRules(entry.Value, $"{group.Name}.{entry.Name}");
            }
            else
            {
                Debug.LogWarning($"[AmmoEffects] GlobalAmmoEffectsRules: unknown {group.Name} subject '{entry.Name}' skipped.");
            }
        }
    }

    private static void ReadPlayers(JsonProperty group, Dictionary<string, List<AmmoEffectRuleConfig>> result)
    {
        var players = ToMap(group.Value);
        if (players.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        foreach (var player in players.EnumerateObject())
        {
            result[player.Name] = ReadRules(player.Value, $"{group.Name}.{player.Name}");
        }
    }

    private static List<AmmoEffectRuleConfig> ReadRules(JsonElement token, string path)
    {
        List<AmmoEffectRuleConfig> rules = [];
        CollectRules(Parse(token), path, rules);
        return rules;
    }

    private static void CollectRules(JsonElement token, string path, List<AmmoEffectRuleConfig> rules)
    {
        if (token.ValueKind == JsonValueKind.Undefined)
        {
            return;
        }

        if (token.ValueKind == JsonValueKind.Array)
        {
            for (var i = 0; i < token.GetArrayLength(); i++)
            {
                CollectRules(Parse(token[i]), $"{path}[{i}]", rules);
            }

            return;
        }

        if (token.ValueKind != JsonValueKind.Object)
        {
            Debug.LogWarning($"[AmmoEffects] GlobalAmmoEffectsRules: '{path}' is not a rule and was skipped.");
            return;
        }

        if (token.TryGetProperty("Operation", out _))
        {
            rules.Add(token.Deserialize<AmmoEffectRuleConfig>(AmmoEffectsJsonReader.Options));
            return;
        }

        var map = ToMap(token);
        if (map.ValueKind != JsonValueKind.Object)
        {
            CollectRules(map, path, rules);
            return;
        }

        foreach (var property in map.EnumerateObject())
        {
            CollectRules(Parse(property.Value), $"{path}.{property.Name}", rules);
        }
    }

    // Also reads a dictionary that was sent as one list of keys and one list of values
    private static JsonElement ToMap(JsonElement token)
    {
        token = Unwrap(Parse(token));
        if (token.ValueKind != JsonValueKind.Object)
        {
            return token;
        }

        var keys = Unwrap(Parse(Property(token, "Key")));
        var values = Unwrap(Parse(Property(token, "Value")));
        if (keys.ValueKind != JsonValueKind.Array || values.ValueKind != JsonValueKind.Array)
        {
            return token;
        }

        Dictionary<string, object> map = [];
        for (var i = 0; i < keys.GetArrayLength(); i++)
        {
            var key = Unwrap(keys[i]);
            if (key.ValueKind != JsonValueKind.String || string.IsNullOrEmpty(key.GetString()))
            {
                continue;
            }

            var value = i < values.GetArrayLength() ? Unwrap(Parse(values[i])) : default;
            map[key.GetString()] = value.ValueKind == JsonValueKind.Undefined ? null : value;
        }

        return JsonSerializer.SerializeToElement(map);
    }

    private static JsonElement Unwrap(JsonElement token)
    {
        while (token.ValueKind == JsonValueKind.Object && TryGetWrapped(token, out var value))
        {
            token = Parse(value);
        }

        return token;
    }

    private static bool TryGetWrapped(JsonElement token, out JsonElement value)
    {
        value = default;
        foreach (var property in token.EnumerateObject())
        {
            if (string.Equals(property.Name, "value", StringComparison.OrdinalIgnoreCase))
            {
                value = property.Value;
            }
            else if (!IsWrapperField(property.Name))
            {
                return false;
            }
        }

        return value.ValueKind != JsonValueKind.Undefined;
    }

    private static bool IsWrapperField(string name)
    {
        return string.Equals(name, "type", StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, "elementsType", StringComparison.OrdinalIgnoreCase)
            || string.Equals(name, "overrided", StringComparison.OrdinalIgnoreCase);
    }

    private static JsonElement Property(JsonElement token, string name)
    {
        return token.TryGetProperty(name, out var value) ? value : default;
    }

    private static JsonElement Parse(JsonElement token)
    {
        if (token.ValueKind == JsonValueKind.Null)
        {
            return default;
        }

        if (token.ValueKind != JsonValueKind.String)
        {
            return token;
        }

        var text = token.GetString();
        if (string.IsNullOrWhiteSpace(text))
        {
            return default;
        }

        return IsJsonContainer(text) ? AmmoEffectsJsonReader.Parse(text) : token;
    }

    private static bool IsJsonContainer(string text)
    {
        var start = text.TrimStart()[0];
        return start is '{' or '[';
    }
}
