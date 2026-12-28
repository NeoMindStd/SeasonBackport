using System;
using System.Collections.Generic;
using System.Text.Json;
using System.Text.Json.Serialization;
using UnityEngine;

namespace EFT.BodyHitReactions;

internal sealed class BodyHitReactionsConfigConverter : JsonConverter<BodyHitReactionsConfig>
{
    public override BodyHitReactionsConfig Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
    {
        using var document = JsonDocument.ParseValue(ref reader);
        BodyHitReactionsConfig config = new();
        var root = document.RootElement;
        if (root.ValueKind == JsonValueKind.Object)
        {
            ReadEffects(Property(root, "Effects"), config);
            ReadRoles(Property(root, "Roles"), config.Roles);
            ReadRoles(Property(root, "ForceOnly"), config.ForceOnly);
        }

        return config;
    }

    public override void Write(Utf8JsonWriter writer, BodyHitReactionsConfig value, JsonSerializerOptions options)
    {
        throw new NotSupportedException();
    }

    private static void ReadEffects(JsonElement effects, BodyHitReactionsConfig config)
    {
        if (effects.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        foreach (var effect in effects.EnumerateObject())
        {
            if (!TryParse(effect.Name, out var id))
            {
                Debug.LogWarning($"[BodyHitReactions] Unknown effect '{effect.Name}' skipped.");
                continue;
            }

            var path = effect.Value.ValueKind == JsonValueKind.String ? effect.Value.GetString() : null;
            if (string.IsNullOrWhiteSpace(path))
            {
                Debug.LogWarning($"[BodyHitReactions] Effect '{effect.Name}' has no bundle path, skipped.");
                continue;
            }

            config.Effects[id] = path;
        }
    }

    private static void ReadRoles(JsonElement roles, Dictionary<WildSpawnType, List<EBodyHitReactionId>> result)
    {
        if (roles.ValueKind != JsonValueKind.Object)
        {
            return;
        }

        foreach (var entry in roles.EnumerateObject())
        {
            // The interop enum has no names for roles added at runtime
            if (EnumHelper<WildSpawnType>.TryGetValueByName(entry.Name, out var role))
            {
                result[role] = ReadIds(entry.Value, entry.Name);
            }
            else
            {
                Debug.LogWarning($"[BodyHitReactions] Unknown role '{entry.Name}' skipped.");
            }
        }
    }

    private static List<EBodyHitReactionId> ReadIds(JsonElement reactions, string role)
    {
        List<EBodyHitReactionId> ids = [];
        if (reactions.ValueKind != JsonValueKind.Array)
        {
            return ids;
        }

        foreach (var reaction in reactions.EnumerateArray())
        {
            if (reaction.ValueKind != JsonValueKind.String || !TryParse(reaction.GetString(), out var id))
            {
                Debug.LogWarning($"[BodyHitReactions] Unknown reaction '{reaction}' for role '{role}' skipped.");
            }
            else if (!ids.Contains(id))
            {
                ids.Add(id);
            }
        }

        return ids;
    }

    private static bool TryParse(string name, out EBodyHitReactionId id)
    {
        return Enum.TryParse(name, true, out id) && Enum.IsDefined(id);
    }

    private static JsonElement Property(JsonElement source, string name)
    {
        return source.TryGetProperty(name, out var value) ? value : default;
    }
}
