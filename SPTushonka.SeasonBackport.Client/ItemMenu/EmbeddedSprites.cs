using System.Collections.Generic;
using SPTushonka.Reflection.Il2Cpp;
using UnityEngine;

namespace SPTushonka.SeasonBackport.ItemMenu;

/// <summary>
///     Sprites made from the png files inside this plugin
/// </summary>
public static class EmbeddedSprites
{
    private static readonly Dictionary<string, Sprite> Sprites = [];

    /// <param name="name">Feature folder and file name, for example ItemModes.FireMode</param>
    public static Sprite Get(string name)
    {
        if (!Sprites.TryGetValue(name, out var sprite))
        {
            sprite = Load(name);
            Sprites[name] = sprite;
        }

        return sprite;
    }

    private static Sprite Load(string name)
    {
        using var stream = typeof(EmbeddedSprites).Assembly.GetManifestResourceStream($"{name}.png");
        if (stream == null)
        {
            return null;
        }

        var data = new byte[stream.Length];
        stream.ReadExactly(data);

        var texture = new Texture2D(2, 2, TextureFormat.RGBA32, false).KeepLoaded();
        texture.LoadImage(data);
        texture.wrapMode = TextureWrapMode.Clamp;
        return Sprite.Create(texture, new Rect(0f, 0f, texture.width, texture.height), new Vector2(0.5f, 0.5f)).KeepLoaded();
    }
}
