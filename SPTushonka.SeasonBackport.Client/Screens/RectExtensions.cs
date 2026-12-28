using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens;

internal static class RectExtensions
{
    public static void Place(this RectTransform rect, Vector2 min, Vector2 max, Vector2 pivot, Vector2 position, Vector2 size)
    {
        rect.anchorMin = min;
        rect.anchorMax = max;
        rect.pivot = pivot;
        rect.sizeDelta = size;
        rect.anchoredPosition = position;
    }

    public static void MoveTo(this RectTransform rect, float x, float y)
    {
        rect.anchoredPosition = new Vector2(x, y);
    }
}
