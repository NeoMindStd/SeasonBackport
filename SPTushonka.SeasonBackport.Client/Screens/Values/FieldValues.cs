using System;
using System.Text.Json;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Reflection;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Values;

/// <summary>
///     Sets serialized fields of the game's own components
/// </summary>
internal static class FieldValues
{
    private const string CurveKeys = ".keys";
    private const BindingFlags Fields = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly;

    public static void Set(Transform root, Component component, string name, JsonElement value)
    {
        if (name.EndsWith(CurveKeys))
        {
            var curve = Find(component, name[..^CurveKeys.Length]).GetValue(component).Cast<AnimationCurve>();
            curve.keys = ReadKeys(value);
            return;
        }

        var field = Find(component, name);
        field.SetValue(component, Read(root, field.FieldType.Name, value));
    }

    private static FieldInfo Find(Component component, string name)
    {
        for (var type = component.GetIl2CppType(); type != null; type = type.BaseType)
        {
            var field = type.GetField(name, Fields);
            if (field != null)
            {
                return field;
            }
        }

        throw new MissingFieldException(component.GetIl2CppType().Name, name);
    }

    private static Il2CppSystem.Object Read(Transform root, string type, JsonElement value)
    {
        return type switch
        {
            nameof(Color) => value.ToColor().BoxIl2CppObject(),
            nameof(Single) => value.GetSingle(),
            nameof(Boolean) => value.GetBoolean(),
            nameof(Sprite) => UiAssets.GetSprite(value),
            _ when value.ValueKind == JsonValueKind.Object => ComponentValues.Find(
                root.Find(value.GetProperty("object").GetString()),
                value.GetProperty("component").GetString()
            ),
            _ => value.GetInt32(),
        };
    }

    private static Il2CppStructArray<Keyframe> ReadKeys(JsonElement value)
    {
        var keys = new Keyframe[value.GetArrayLength()];
        for (var i = 0; i < keys.Length; i++)
        {
            var key = value[i];
            keys[i] = new Keyframe(
                key[0].GetSingle(),
                key[1].GetSingle(),
                key[2].GetSingle(),
                key[3].GetSingle(),
                key[5].GetSingle(),
                key[6].GetSingle()
            )
            {
                weightedMode = (WeightedMode)key[4].GetInt32(),
            };
        }

        return keys;
    }
}
