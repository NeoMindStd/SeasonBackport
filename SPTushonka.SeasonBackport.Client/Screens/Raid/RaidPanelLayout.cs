using EFT.UI;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Raid;

internal static class RaidPanelLayout
{
    private const string DetailsCopy = "Details";
    private const float Right = -30f;

    private static readonly Color32 BackColor = new(0, 0, 0, 181);
    private static readonly Color32 TextColor = new(176, 186, 193, 255);

    public static void Fit(EftBattleUIScreen screen)
    {
        var root = screen.transform;
        root.Find("QuickAccessPanel")?.Cast<RectTransform>().MoveTo(0f, -10f);

        FitPanel(root.Find("AzimuthPanel"), 62.36f, "Azimuth");
        FitAmmo(root.Find("AmmoPanel"));
        FitOpticCrate(root.Find("OpticCratePanel"));
        FitTime(root.Find("GameTimePanel"));
        FitTactical(root.Find("TacticalInteractionPanel"));
    }

    public static void ShowDetails(AmmoCountPanel panel, string details)
    {
        var copy = panel._ammoDetails.transform.Find(DetailsCopy);
        if (copy != null)
        {
            copy.GetComponent<TextMeshProUGUI>().text = details;
        }
    }

    private static TextMeshProUGUI FitPanel(Transform panel, float y, string textName)
    {
        if (panel == null)
        {
            return null;
        }

        panel.Cast<RectTransform>().MoveTo(Right, y);
        panel.GetComponent<Image>().color = BackColor;

        var text = panel.Find(textName).GetComponent<TextMeshProUGUI>();
        text.color = TextColor;
        return text;
    }

    private static void FitAmmo(Transform panel)
    {
        var ammo = FitPanel(panel, 65f, "Ammo");
        if (ammo == null)
        {
            return;
        }

        SetPadding(panel, 15, 15, 2);

        var details = panel.GetComponent<AmmoCountPanel>()._ammoDetails;
        details.color = TextColor;
        details.verticalAlignment = VerticalAlignmentOptions.Middle;
        details.rectTransform.MoveTo(0f, -4f);

        var back = new GameObject("Image").AddComponent<Image>();
        back.color = BackColor;
        back.transform.SetParent(details.transform, false);
        back.transform.SetAsFirstSibling();
        back.rectTransform.Place(Vector2.zero, Vector2.one, new Vector2(0.5f, 0.5f), new Vector2(-10f, 0f), new Vector2(50f, 0f));

        AddDetailsCopy(details);
    }

    // The background is a child of the text and hides it, so a second text lies on top
    private static void AddDetailsCopy(TextMeshProUGUI details)
    {
        var copy = Object.Instantiate(details, details.transform, false);
        for (var i = copy.transform.childCount - 1; i >= 0; i--)
        {
            Object.DestroyImmediate(copy.transform.GetChild(i).gameObject);
        }

        copy.name = DetailsCopy;
        copy.gameObject.SetActive(true);
        copy.rectTransform.MoveTo(0f, 30f);
    }

    private static void FitOpticCrate(Transform panel)
    {
        if (FitPanel(panel, 108.4f, "Value") != null)
        {
            SetHeight(panel, 38f);
        }
    }

    private static void FitTactical(Transform panel)
    {
        if (FitPanel(panel, 148.4f, "Value") != null)
        {
            panel.gameObject.AddComponent<LayoutElement>().preferredHeight = 58f;
        }
    }

    private static void FitTime(Transform panel)
    {
        var value = FitPanel(panel, 108.4f, "Value");
        if (value == null)
        {
            return;
        }

        value.fontSize = 30f;
        SetPadding(panel, 0, 3, 0);
        SetWidth(panel, 133f);
        SetWidth(value.transform, 80f);
        SetHeight(value.transform, 33f);

        var icon = panel.Find("Icon");
        SetWidth(icon, 38f);
        SetHeight(icon, 38f);
    }

    private static void SetPadding(Transform panel, int left, int right, int vertical)
    {
        var padding = panel.GetComponent<HorizontalLayoutGroup>().padding;
        padding.left = left;
        padding.right = right;
        padding.top = vertical;
        padding.bottom = vertical;
    }

    private static void SetWidth(Transform target, float width)
    {
        var element = GetLayout(target);
        element.minWidth = width;
        element.preferredWidth = width;
    }

    private static void SetHeight(Transform target, float height)
    {
        var element = GetLayout(target);
        element.minHeight = height;
        element.preferredHeight = height;
    }

    private static LayoutElement GetLayout(Transform target)
    {
        var element = target.GetComponent<LayoutElement>();
        return element != null ? element : target.gameObject.AddComponent<LayoutElement>();
    }
}
