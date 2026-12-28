using System.Collections.Generic;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI.Seasons;

internal sealed class SeasonalRewardSpriteSwap
{
    private static readonly Color _selectedTextColor = new Color32(217, 217, 217, 255);

    private readonly List<Entry> _entries = [];
    private readonly List<ColorEntry> _textColors = [];

    public SeasonalRewardSpriteSwap(PrefabLinks links, string path, Transform tile)
    {
        var prefix = $"{path}|SeasonalRewardSpriteSwap.";
        while (links.Find<Image>($"{prefix}_entries[{_entries.Count}].Image") is var image && image != null)
        {
            image = FindCopy(image, tile);
            if (image == null)
            {
                return;
            }

            var entry = $"{prefix}_entries[{_entries.Count}]";
            _entries.Add(new Entry(image, links.Find<Sprite>(entry + ".Normal"), links.Find<Sprite>(entry + ".Selected")));
        }

        while (links.Find<Graphic>($"{prefix}_textColors[{_textColors.Count}].Graphic") is var graphic && graphic != null)
        {
            graphic = FindCopy(graphic, tile);
            if (graphic == null)
            {
                return;
            }

            _textColors.Add(new ColorEntry(graphic));
        }
    }

    public bool IsEmpty
    {
        get { return _entries.Count == 0 && _textColors.Count == 0; }
    }

    public void SetSelected(bool selected)
    {
        foreach (var entry in _entries)
        {
            var sprite = selected ? entry.Selected : entry.Normal;
            if (sprite != null)
            {
                entry.Image.sprite = sprite;
            }
        }

        foreach (var color in _textColors)
        {
            color.Graphic.color = selected ? _selectedTextColor : color.Normal;
        }
    }

    // The links point into the template that the tile was copied from
    private static T FindCopy<T>(T part, Transform tile)
        where T : Component
    {
        var path = part.name;
        var parent = part.transform.parent;
        while (parent.parent != null)
        {
            path = $"{parent.name}/{path}";
            parent = parent.parent;
        }

        return tile.name.StartsWith(parent.name) ? tile.Find(path)?.GetComponent<T>() : null;
    }

    private sealed class Entry(Image image, Sprite normal, Sprite selected)
    {
        public Image Image { get; } = image;

        public Sprite Normal { get; } = normal;

        public Sprite Selected { get; } = selected;
    }

    private sealed class ColorEntry(Graphic graphic)
    {
        public Graphic Graphic { get; } = graphic;

        public Color Normal { get; } = graphic.color;
    }
}
