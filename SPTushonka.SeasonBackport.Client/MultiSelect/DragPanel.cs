using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using JsonType;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.MultiSelect;

/// <summary>
///     Color and border behind the picture of a dragged item
/// </summary>
public static class DragPanel
{
    private const string PanelName = "Color Panel";
    private const string BorderName = "Border";
    private const float Alpha = 77f / 255f;

    public static void Show(DraggedItemView view)
    {
        var panel = view.transform.Find(PanelName);
        if (panel == null)
        {
            AddPanel(view.transform, view._item);
        }
        else
        {
            panel.GetComponent<Image>().color = GetColor(view._item);
        }

        view.transform.Find(BorderName).gameObject.SetActive(true);
    }

    public static void AddPanel(Transform parent, Item item)
    {
        var image = new GameObject(PanelName).AddComponent<Image>();
        image.gameObject.layer = parent.gameObject.layer;
        image.color = GetColor(item);
        image.raycastTarget = false;

        var rect = image.rectTransform;
        rect.SetParent(parent, false);
        rect.SetAsFirstSibling();
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.one;
        rect.anchoredPosition = Vector2.zero;
        rect.sizeDelta = new Vector2(-2f, -2f);
    }

    public static void AddBorder(Transform parent, DraggedItemView view)
    {
        Object.Instantiate(view.transform.Find(BorderName), parent, false);
    }

    private static Color GetColor(Item item)
    {
        var color = TaxonomyColorExtension.ToColor(item.BackgroundColor);
        color.a = Alpha;
        return color;
    }
}
