using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.MultiSelect;

public static class SelectionFrame
{
    private const string BorderSprite = "Allscreens_Borders_Default";
    private const string PatternSprite = "Sesons_PerkTemplate_Background-Grid";

    private static RectTransform _frame;

    public static void Show(ItemUiContext uiContext, Rect area)
    {
        if (_frame == null)
        {
            _frame = Create(uiContext.DragLayer);
        }

        _frame.gameObject.SetActive(true);
        _frame.SetAsLastSibling();
        _frame.position = new Vector3(area.center.x, area.center.y, uiContext.DragLayer.position.z);
        _frame.sizeDelta = area.size / (Vector2)_frame.lossyScale;
    }

    public static void Hide()
    {
        if (_frame != null)
        {
            _frame.gameObject.SetActive(false);
        }
    }

    private static RectTransform Create(Transform parent)
    {
        Sprite border = null;
        Sprite pattern = null;
        foreach (var sprite in Resources.FindObjectsOfTypeAll<Sprite>())
        {
            switch (sprite.name)
            {
                case BorderSprite:
                    border = sprite;
                    break;
                case PatternSprite:
                    pattern = sprite;
                    break;
            }
        }

        var frame = AddImage(parent, "MultiSelectFrame", new Color(0.914f, 0.925f, 0.871f, border == null ? 0f : 0.8f));
        frame.sprite = border;
        frame.type = Image.Type.Sliced;
        frame.fillCenter = false;

        Stretch(AddImage(frame.transform, "Background", new Color(0.914f, 0.925f, 0.871f, 0.278f)));
        if (pattern != null)
        {
            var fill = AddImage(frame.transform, "Fill", new Color(1f, 1f, 1f, 0.38f));
            fill.sprite = pattern;
            fill.type = Image.Type.Tiled;
            Stretch(fill);
        }

        return frame.rectTransform;
    }

    private static Image AddImage(Transform parent, string name, Color color)
    {
        var image = new GameObject(name).AddComponent<Image>();
        image.color = color;
        image.raycastTarget = false;
        image.transform.SetParent(parent, false);
        return image;
    }

    private static void Stretch(Image image)
    {
        var rect = image.rectTransform;
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.offsetMin = Vector2.zero;
        rect.offsetMax = Vector2.zero;
    }
}
