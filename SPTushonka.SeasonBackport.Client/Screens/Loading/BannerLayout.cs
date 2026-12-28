using EFT.UI.Matchmaker;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Loading;

internal static class BannerLayout
{
    private static readonly Vector2 _topLeft = new(0f, 1f);
    private static readonly Vector2 _middleLeft = new(0f, 0.5f);
    private static readonly Vector2 _middleRight = new(1f, 0.5f);
    private static readonly Vector2 _center = new(0.5f, 0.5f);
    private static readonly Color _descriptionColor = new(0.029f, 0.029f, 0.029f, 0.7412f);

    public static void Fit(MatchmakerBannersPanel panel, TMPro.TMP_Text locationName)
    {
        if (panel == null || locationName == null)
        {
            return;
        }

        var root = panel.transform.Cast<RectTransform>();
        root.anchoredPosition = new Vector2(460f, root.anchoredPosition.y);

        FitLocationName(root, locationName.rectTransform);

        panel._bannerImagesPlaceholder.Place(Vector2.zero, Vector2.one, _topLeft, Vector2.zero, Vector2.zero);
        panel._bannerPagesPlaceholder.Place(_middleLeft, _middleRight, _center, new Vector2(0f, -306f), new Vector2(0f, 54f));

        FitDescription(panel);
        FitImage(panel._bannerImageTemplate);
    }

    private static void FitLocationName(RectTransform root, RectTransform name)
    {
        var holder = name.parent.Cast<RectTransform>();
        holder.SetParent(root, false);
        holder.SetAsFirstSibling();
        holder.Place(_topLeft, _topLeft, _topLeft, Vector2.zero, new Vector2(300f, 27f));
        name.Place(_middleLeft, _middleLeft, _middleLeft, new Vector2(8f, 0f), Vector2.zero);
        holder.Find("Icon")?.gameObject.SetActive(false);

        var background = holder.Find("Background");
        if (background != null)
        {
            background.Cast<RectTransform>().Place(_middleLeft, _middleRight, _center, Vector2.zero, new Vector2(0f, 29f));
        }
    }

    private static void FitDescription(MatchmakerBannersPanel panel)
    {
        var header = panel._bannerHeader;
        var text = panel._bannerDescription;
        header.characterSpacing = 1f;
        header.lineSpacing = 1f;
        text.lineSpacing = 0f;

        var holder = header.transform.parent.Cast<RectTransform>();
        holder.Place(_middleLeft, _middleRight, new Vector2(0.5f, 0f), new Vector2(0f, -270f), Vector2.zero);

        var background = holder.GetComponent<Image>();
        if (background != null)
        {
            background.color = _descriptionColor;
        }

        var layout = holder.GetComponent<VerticalLayoutGroup>();
        if (layout != null)
        {
            layout.padding = new RectOffset(10, 10, 10, 10);
        }
    }

    private static void FitImage(MatchmakerBanner template)
    {
        template._bannerImage.preserveAspect = true;
        template._bannerImage.rectTransform.sizeDelta = new Vector2(20f, 20f);
    }
}
