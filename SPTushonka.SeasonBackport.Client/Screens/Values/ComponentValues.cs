using System;
using System.Text.Json;
using EFT.UI;
using Il2CppInterop.Runtime;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Values;

internal static class ComponentValues
{
    public static void Set(Transform root, Transform target, string name, JsonElement values)
    {
        if (name == nameof(GameObject))
        {
            target.gameObject.SetActive(values.GetProperty("m_IsActive").GetBoolean());
            return;
        }

        var component = Find(target, name) ?? Add(target.gameObject, name);
        foreach (var value in values.EnumerateObject())
        {
            if (!SetProperty(component, name, value.Name, value.Value))
            {
                FieldValues.Set(root, component, value.Name, value.Value);
            }
        }
    }

    public static Component Find(Transform target, string name)
    {
        foreach (var component in target.GetComponents<Component>())
        {
            if (component != null && component.GetIl2CppType().Name == name)
            {
                return component;
            }
        }

        return null;
    }

    private static Component Add(GameObject target, string name)
    {
        var type = name switch
        {
            nameof(Image) => Il2CppType.Of<Image>(),
            nameof(LayoutElement) => Il2CppType.Of<LayoutElement>(),
            nameof(PixelPerfectSpriteScaler) => Il2CppType.Of<PixelPerfectSpriteScaler>(),
            _ => throw new NotSupportedException($"{target.name} has no {name}"),
        };
        return target.AddComponent(type);
    }

    private static bool SetProperty(Component component, string name, string field, JsonElement value)
    {
        if (field == "m_Enabled")
        {
            component.Cast<Behaviour>().enabled = value.GetBoolean();
            return true;
        }

        return name switch
        {
            nameof(RectTransform) => SetRect(component.Cast<RectTransform>(), field, value),
            nameof(Image) => SetImage(component.Cast<Image>(), field, value),
            nameof(LayoutElement) => SetElement(component.Cast<LayoutElement>(), field, value),
            nameof(CustomTextMeshProUGUI) or nameof(TextMeshProUGUI) => SetText(component.Cast<TMP_Text>(), field, value),
            nameof(HorizontalLayoutGroup) or nameof(VerticalLayoutGroup) => SetGroup(
                component.Cast<HorizontalOrVerticalLayoutGroup>(),
                field,
                value
            ),
            nameof(GridLayoutGroup) => SetGrid(component.Cast<GridLayoutGroup>(), field, value),
            nameof(ScrollRect) => SetScroll(component.Cast<ScrollRect>(), field, value),
            nameof(CanvasRenderer) => SetRenderer(component.Cast<CanvasRenderer>(), field, value),
            _ => false,
        };
    }

    private static bool SetRect(RectTransform rect, string field, JsonElement value)
    {
        switch (field)
        {
            case "m_AnchorMin":
                rect.anchorMin = value.ToVector();
                break;
            case "m_AnchorMax":
                rect.anchorMax = value.ToVector();
                break;
            case "m_Pivot":
                rect.pivot = value.ToVector();
                break;
            case "m_SizeDelta":
                rect.sizeDelta = value.ToVector();
                break;
            case "m_AnchoredPosition":
                rect.anchoredPosition = value.ToVector();
                break;
            default:
                throw new NotSupportedException($"{rect.name} {field}");
        }

        return true;
    }

    private static bool SetImage(Image image, string field, JsonElement value)
    {
        switch (field)
        {
            case "m_Color":
                image.color = value.ToColor();
                break;
            case "m_Sprite":
                image.sprite = UiAssets.GetSprite(value);
                break;
            case "m_Material":
                image.material = UiAssets.GetMaterial(value);
                break;
            case "m_Type":
                image.type = (Image.Type)value.GetInt32();
                break;
            case "m_PreserveAspect":
                image.preserveAspect = value.GetBoolean();
                break;
            case "m_PixelsPerUnitMultiplier":
                image.pixelsPerUnitMultiplier = value.GetSingle();
                break;
            case "m_RaycastTarget":
                image.raycastTarget = value.GetBoolean();
                break;
            default:
                return false;
        }

        return true;
    }

    private static bool SetText(TMP_Text text, string field, JsonElement value)
    {
        switch (field)
        {
            case "m_fontColor":
                text.color = value.ToColor();
                break;
            case "m_fontSize":
                text.fontSize = value.GetSingle();
                break;
            case "m_enableAutoSizing":
                text.enableAutoSizing = value.GetBoolean();
                break;
            case "m_fontSizeMin":
                text.fontSizeMin = value.GetSingle();
                break;
            case "m_fontSizeMax":
                text.fontSizeMax = value.GetSingle();
                break;
            case "m_lineSpacing":
                text.lineSpacing = value.GetSingle();
                break;
            case "m_characterSpacing":
                text.characterSpacing = value.GetSingle();
                break;
            case "m_TextWrappingMode":
                text.textWrappingMode = (TextWrappingModes)value.GetInt32();
                break;
            case "m_overflowMode":
                text.overflowMode = (TextOverflowModes)value.GetInt32();
                break;
            default:
                return false;
        }

        return true;
    }

    private static bool SetElement(LayoutElement element, string field, JsonElement value)
    {
        switch (field)
        {
            case "m_IgnoreLayout":
                element.ignoreLayout = value.GetBoolean();
                break;
            case "m_MinWidth":
                element.minWidth = value.GetSingle();
                break;
            case "m_MinHeight":
                element.minHeight = value.GetSingle();
                break;
            case "m_PreferredWidth":
                element.preferredWidth = value.GetSingle();
                break;
            case "m_PreferredHeight":
                element.preferredHeight = value.GetSingle();
                break;
            default:
                return false;
        }

        return true;
    }

    private static bool SetGroup(HorizontalOrVerticalLayoutGroup group, string field, JsonElement value)
    {
        switch (field)
        {
            case "m_Padding":
                group.padding = value.ToPadding();
                break;
            case "m_Spacing":
                group.spacing = value.GetSingle();
                break;
            default:
                return false;
        }

        return true;
    }

    private static bool SetGrid(GridLayoutGroup grid, string field, JsonElement value)
    {
        switch (field)
        {
            case "m_Padding":
                grid.padding = value.ToPadding();
                break;
            case "m_CellSize":
                grid.cellSize = value.ToVector();
                break;
            case "m_Spacing":
                grid.spacing = value.ToVector();
                break;
            case "m_ConstraintCount":
                grid.constraintCount = value.GetInt32();
                break;
            default:
                return false;
        }

        return true;
    }

    private static bool SetScroll(ScrollRect scroll, string field, JsonElement value)
    {
        if (field != "m_ScrollSensitivity")
        {
            return false;
        }

        scroll.scrollSensitivity = value.GetSingle();
        return true;
    }

    private static bool SetRenderer(CanvasRenderer renderer, string field, JsonElement value)
    {
        if (field != "m_CullTransparentMesh")
        {
            return false;
        }

        renderer.cullTransparentMesh = value.GetBoolean();
        return true;
    }
}
