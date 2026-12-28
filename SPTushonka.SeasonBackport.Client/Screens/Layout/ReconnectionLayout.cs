using EFT.UI;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Layout;

internal static class ReconnectionLayout
{
    private static readonly Vector2 _topCenter = new(0.5f, 1f);

    public static void Fit(ReconnectionScreen screen)
    {
        var root = screen.transform;
        FitCaptions(root);

        Rect(screen._reconnectButton).MoveTo(0f, 150f);
        Rect(screen._backButton).MoveTo(0f, 150f);
        Rect(screen._levelPanel).MoveTo(-402f, -190f);
        Move(root.Find("LeaveButtonRedBackground"), 84f);
        Move(root.Find("Warning Panel"), 300f);

        var leave = Rect(screen._exitButton);
        leave.pivot = new Vector2(0.5f, 0f);
        leave.MoveTo(0f, 56f);
        screen._exitButton._fontSize = 36;
        screen._exitButton.UpdateFontSize();

        var player = root.Find("PlayerModelView")?.Cast<RectTransform>();
        if (player != null)
        {
            player.sizeDelta = new Vector2(500f, player.sizeDelta.y);
        }
    }

    private static void FitCaptions(Transform root)
    {
        var top = root.Find("TopCaption");
        var bottom = root.Find("BottomCaption");
        if (top == null || bottom == null)
        {
            return;
        }

        var holder = new GameObject("CaptionsHolder").AddComponent<RectTransform>();
        holder.SetParent(root, false);
        holder.SetSiblingIndex(top.GetSiblingIndex());
        holder.Place(_topCenter, _topCenter, _topCenter, Vector2.zero, Vector2.zero);

        var layout = holder.gameObject.AddComponent<VerticalLayoutGroup>();
        layout.padding = new RectOffset(0, 0, 15, 0);
        layout.spacing = 5f;
        layout.childAlignment = TextAnchor.MiddleCenter;
        layout.childForceExpandWidth = false;
        layout.childForceExpandHeight = false;

        var fitter = holder.gameObject.AddComponent<ContentSizeFitter>();
        fitter.horizontalFit = ContentSizeFitter.FitMode.PreferredSize;
        fitter.verticalFit = ContentSizeFitter.FitMode.PreferredSize;

        top.SetParent(holder, false);
        bottom.SetParent(holder, false);
    }

    private static void Move(Transform part, float y)
    {
        part?.Cast<RectTransform>().MoveTo(0f, y);
    }

    private static RectTransform Rect(Component part)
    {
        return part.transform.Cast<RectTransform>();
    }
}
