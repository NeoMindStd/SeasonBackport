using System.Collections.Generic;
using System.Text.Json;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Values;

/// <summary>
///     Sprites and materials by name. The png files of this plugin replace the ones of the game
/// </summary>
internal static class UiAssets
{
    private static readonly Dictionary<string, Sprite> Sprites = [];
    private static readonly Dictionary<string, Material> Materials = [];

    public static Sprite GetSprite(JsonElement asset)
    {
        if (asset.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        var border = asset.TryGetProperty("border", out var value) ? value.GetSingle() : 0f;
        return GetSprite(asset.GetProperty("name").GetString(), border);
    }

    public static Sprite GetSprite(string name, float border = 0f)
    {
        if (!Sprites.TryGetValue(name, out var sprite) || sprite == null)
        {
            sprite = LoadEmbedded(name, border) ?? AddBorder(FindLoaded<Sprite>(name), border);
            Sprites[name] = sprite;
        }

        return sprite;
    }

    public static Material GetMaterial(JsonElement asset)
    {
        if (asset.ValueKind == JsonValueKind.Null)
        {
            return null;
        }

        var name = asset.GetProperty("name").GetString();
        if (!Materials.TryGetValue(name, out var material) || material == null)
        {
            material = FindLoaded<Material>(name);
            Materials[name] = material;
        }

        return material;
    }

    private static T FindLoaded<T>(string name)
        where T : Object
    {
        foreach (var asset in Resources.FindObjectsOfTypeAll<T>())
        {
            if (asset.name == name)
            {
                return asset;
            }
        }

        throw new KeyNotFoundException($"{typeof(T).Name} {name} is not loaded");
    }

    private static Sprite LoadEmbedded(string name, float border)
    {
        using var stream = typeof(UiAssets).Assembly.GetManifestResourceStream($"Screens.Values.{name}.png");
        if (stream == null)
        {
            return null;
        }

        var data = new byte[stream.Length];
        stream.ReadExactly(data);

        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false).KeepLoaded();
        texture.LoadImage(data);
        texture.filterMode = border > 0f ? FilterMode.Point : FilterMode.Bilinear;
        texture.wrapMode = TextureWrapMode.Clamp;
        return Create(texture, new Rect(0f, 0f, texture.width, texture.height), 100f, border);
    }

    private static Sprite AddBorder(Sprite sprite, float border)
    {
        return border > 0f ? Create(sprite.texture, sprite.textureRect, sprite.pixelsPerUnit, border) : sprite;
    }

    private static Sprite Create(Texture2D texture, Rect area, float pixelsPerUnit, float border)
    {
        var borders = new Vector4(border, border, border, border);
        return Sprite.Create(texture, area, new Vector2(0.5f, 0.5f), pixelsPerUnit, 0, SpriteMeshType.FullRect, borders).KeepLoaded();
    }
}
