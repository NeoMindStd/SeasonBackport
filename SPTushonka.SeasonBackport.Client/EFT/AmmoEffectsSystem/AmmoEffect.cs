using System.Collections.Generic;
using UnityEngine;

namespace EFT.AmmoEffectsSystem;

public class AmmoEffect
{
    public List<string> EffectId = [];
    public EAmmoEffectPhase Phases;
    public List<AmmoEffectProperty> Data = [];
    public string Preset;

    public bool TryGetInt(string key, out int value)
    {
        var found = TryGet<IntAmmoEffectProperty>(key, out var property);
        value = found ? property.Value : 0;
        return found;
    }

    public bool TryGetFloat(string key, out float value)
    {
        var found = TryGet<FloatAmmoEffectProperty>(key, out var property);
        value = found ? property.Value : 0f;
        return found;
    }

    public bool TryGetString(string key, out string value)
    {
        var found = TryGet<StringAmmoEffectProperty>(key, out var property);
        value = found ? property.Value : null;
        return found;
    }

    public bool TryGetBool(string key, out bool value)
    {
        var found = TryGet<BoolAmmoEffectProperty>(key, out var property);
        value = found && property.Value;
        return found;
    }

    public bool TryGetCurve(string key, out AnimationCurve value)
    {
        var found = TryGet<CurveAmmoEffectProperty>(key, out var property);
        value = found ? property.Value?.ToAnimationCurve() ?? new AnimationCurve() : null;
        return found;
    }

    private bool TryGet<TProperty>(string key, out TProperty property)
        where TProperty : AmmoEffectProperty
    {
        property = null;
        if (Data == null || string.IsNullOrEmpty(key))
        {
            return false;
        }

        foreach (var entry in Data)
        {
            if (entry is TProperty match && match.Key == key)
            {
                property = match;
                return true;
            }
        }

        return false;
    }
}
