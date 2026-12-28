using System;
using System.Collections.Generic;
using System.Reflection;
using UnityEngine;

namespace EFT.AmmoEffectsSystem;

public sealed class AmmoEffectParser(AmmoEffectsRegistry registry)
{
    private readonly AmmoEffectsRegistry _registry = registry;
    private readonly AmmoEffectsJsonReader _jsonReader = new();

    public List<IAmmoEffect> ParseEffects(string json, string ownerId)
    {
        List<IAmmoEffect> effects = [];
        if (string.IsNullOrWhiteSpace(json))
        {
            return effects;
        }

        foreach (var data in _jsonReader.ReadAppliedEffects(json))
        {
            var id = FirstEffectId(data);
            if (string.IsNullOrEmpty(id))
            {
                continue;
            }

            if (TryParse(id, data, out var effect))
            {
                effects.Add(effect);
            }
            else
            {
                Debug.LogWarning($"[AmmoEffects] Unknown effect '{id}' in {ownerId}, regenerate effect classes.");
            }
        }

        return effects;
    }

    private static string FirstEffectId(AmmoEffect data)
    {
        if (data?.EffectId != null)
        {
            foreach (var id in data.EffectId)
            {
                if (!string.IsNullOrEmpty(id))
                {
                    return id;
                }
            }
        }

        return null;
    }

    private bool TryParse(string id, AmmoEffect data, out IAmmoEffect effect)
    {
        effect = _registry.TryParseId(id, out var effectId) ? _registry.CreateEffect(effectId) : null;
        if (effect == null)
        {
            return false;
        }

        effect.Phases = data.Phases;
        Fill(effect, data);
        return true;
    }

    private static void Fill(IAmmoEffect effect, AmmoEffect data)
    {
        foreach (var property in effect.GetType().GetProperties(BindingFlags.Instance | BindingFlags.Public))
        {
            if (property.CanWrite && TryReadValue(data, property.Name, property.PropertyType, out var value))
            {
                property.SetValue(effect, value);
            }
        }
    }

    private static bool TryReadValue(AmmoEffect data, string name, Type type, out object value)
    {
        value = null;
        if (type == typeof(int))
        {
            if (data.TryGetInt(name, out var integer))
            {
                value = integer;
            }
        }
        else if (type == typeof(float))
        {
            if (data.TryGetFloat(name, out var number))
            {
                value = number;
            }
        }
        else if (type == typeof(string))
        {
            if (data.TryGetString(name, out var text))
            {
                value = text;
            }
        }
        else if (type == typeof(bool))
        {
            if (data.TryGetBool(name, out var flag))
            {
                value = flag;
            }
        }
        else if (type == typeof(AnimationCurve) && data.TryGetCurve(name, out var curve))
        {
            value = curve;
        }

        return value != null;
    }
}
