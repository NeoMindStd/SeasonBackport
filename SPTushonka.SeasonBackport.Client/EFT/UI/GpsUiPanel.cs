using System;
using Il2CppInterop.Runtime.Attributes;
using SPTushonka.SeasonBackport.Gps;
using SPTushonka.SeasonBackport.ItemMenu;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace EFT.UI;

public class GpsUiPanel(IntPtr pointer) : MonoBehaviour(pointer)
{
    private const float Gap = 1.6f;
    private const float Height = 58f;
    private const float TextWidth = 133f;
    private const int ArrivedDistance = -2;

    private static readonly Color BackgroundColor = new(0f, 0f, 0f, 0.71f);
    private static readonly Color TextColor = new(0.69f, 0.729f, 0.757f);

    private static GpsUiPanel _instance;

    private BattleUIComponentAnimation _animation;
    private CanvasGroup _group;
    private GameObject _arrow;
    private GameObject _arrived;
    private TextMeshProUGUI _distance;
    private TextMeshProUGUI _name;
    private string _meters;
    private int _shownDistance;
    private Player _player;
    private IGpsPointData _pointData;

    /// <summary>
    ///     Show the panel above the raid time when the player carries a GPS
    /// </summary>
    /// <param name="timePanel">Panel with the raid time</param>
    public static void Show(LocationTimeUIPanel timePanel)
    {
        var controller = GpsRaid.Controller;
        if (controller == null || !GpsRaid.IsCarried() || controller.SelectedPoint == null)
        {
            return;
        }

        if (_instance == null)
        {
            _instance = Create(timePanel);
        }

        _instance.Show(controller.SelectedPoint, controller.Player);
    }

    public static void Hide()
    {
        if (_instance != null && _instance._pointData != null)
        {
            _instance._animation.Hide();
        }
    }

    internal static void Reset()
    {
        if (_instance != null)
        {
            _instance._player = null;
            _instance._pointData = null;
            _instance.gameObject.SetActive(false);
        }
    }

    public void Update()
    {
        if (_pointData != null && _group.alpha > 0f)
        {
            UpdateValues();
        }
    }

    [HideFromIl2Cpp]
    private void Show(IGpsPointData pointData, Player player)
    {
        _pointData = pointData;
        _player = player;
        _meters = "UI/Gps/Meter".Localized();
        _shownDistance = -1;
        _name.text = pointData.Name.Localized();
        gameObject.SetActive(true);
        UpdateValues();
        _animation.Show(true);
    }

    private void UpdateValues()
    {
        if (_player == null)
        {
            return;
        }

        var isNear = _pointData.IsNear;
        _arrow.SetActive(!isNear);
        _arrived.SetActive(isNear);
        if (isNear)
        {
            if (_shownDistance != ArrivedDistance)
            {
                _shownDistance = ArrivedDistance;
                _distance.text = "UI/Gps/YouAreHere".Localized();
            }

            return;
        }

        var offset = _pointData.DistanceVector;
        var distance = Mathf.RoundToInt(offset.magnitude);
        if (distance != _shownDistance)
        {
            _shownDistance = distance;
            _distance.text = $"{distance}{_meters}";
        }

        var view = Quaternion.Euler(0f, _player.MovementContext.Rotation.x, 0f) * Vector3.forward;
        _arrow.transform.localRotation = Quaternion.Euler(0f, 0f, -Vector3.SignedAngle(view, -offset, Vector3.up));
    }

    private static GpsUiPanel Create(LocationTimeUIPanel timePanel)
    {
        var timeRect = timePanel.transform.Cast<RectTransform>();
        var root = CreateRect("GpsPanel", timeRect.parent);
        root.anchorMin = timeRect.anchorMin;
        root.anchorMax = timeRect.anchorMax;
        root.pivot = new Vector2(1f, 0f);
        root.sizeDelta = new Vector2(Height + 2f + TextWidth, Height);

        var timeArea = timeRect.rect;
        var position = timeRect.anchoredPosition;
        root.anchoredPosition = new Vector2(position.x + timeArea.xMax, position.y + timeArea.yMax + Gap);

        var panel = root.gameObject.AddComponent<GpsUiPanel>();
        panel._group = root.gameObject.AddComponent<CanvasGroup>();
        panel._group.alpha = 0f;
        panel._group.blocksRaycasts = false;
        panel._animation = root.gameObject.AddComponent<BattleUIComponentAnimation>();
        panel._animation._canvasGroup = panel._group;

        var compass = CreateBox("ArrowContainer", root, 0f, Height);
        panel._arrow = CreateIcon("Arrow", compass, "Arrow", 19f);
        panel._arrived = CreateIcon("Point", compass, "OnPlace", 21f);
        CreateIcon("RoundBorder", compass, "RoundFrame", Height - 10f);
        CreateIcon("Border", compass, "SquareFrame", Height);

        var texts = CreateBox("TextContainer", root, Height + 2f, TextWidth);
        var font = timePanel._timePanel.font;
        panel._distance = CreateText("DistanceLabel", texts, font, 36.5f, 13f, 16f, TextAlignmentOptions.MidlineLeft);
        panel._name = CreateText("ExitLabel", texts, font, 8.5f, 25f, 22f, TextAlignmentOptions.TopLeft);
        panel._name.fontStyle = FontStyles.Bold;
        panel._name.enableAutoSizing = true;
        panel._name.fontSizeMin = 14f;
        panel._name.fontSizeMax = 22f;
        panel._name.characterSpacing = -1f;
        panel._name.lineSpacing = -30f;
        panel._name.textWrappingMode = TextWrappingModes.Normal;
        panel._name.overflowMode = TextOverflowModes.Ellipsis;
        return panel;
    }

    private static RectTransform CreateRect(string name, Transform parent)
    {
        var host = new GameObject(name) { layer = parent.gameObject.layer };
        var rect = host.AddComponent<RectTransform>();
        rect.SetParent(parent, false);
        return rect;
    }

    private static RectTransform CreateBox(string name, Transform parent, float x, float width)
    {
        var rect = CreateRect(name, parent);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = Vector2.zero;
        rect.anchoredPosition = new Vector2(x, 0f);
        rect.sizeDelta = new Vector2(width, Height);

        var background = rect.gameObject.AddComponent<Image>();
        background.color = BackgroundColor;
        background.raycastTarget = false;
        return rect;
    }

    private static GameObject CreateIcon(string name, Transform parent, string icon, float size)
    {
        var rect = CreateRect(name, parent);
        rect.sizeDelta = new Vector2(size, size);

        var image = rect.gameObject.AddComponent<Image>();
        image.sprite = EmbeddedSprites.Get($"Gps.{icon}");
        image.raycastTarget = false;
        return rect.gameObject;
    }

    private static TextMeshProUGUI CreateText(
        string name,
        Transform parent,
        TMP_FontAsset font,
        float bottom,
        float height,
        float size,
        TextAlignmentOptions alignment
    )
    {
        var rect = CreateRect(name, parent);
        rect.anchorMin = Vector2.zero;
        rect.anchorMax = Vector2.zero;
        rect.pivot = Vector2.zero;
        rect.anchoredPosition = new Vector2(10f, bottom);
        rect.sizeDelta = new Vector2(TextWidth - 20f, height);

        var text = rect.gameObject.AddComponent<TextMeshProUGUI>();
        text.font = font;
        text.fontSize = size;
        text.color = TextColor;
        text.alignment = alignment;
        text.raycastTarget = false;
        return text;
    }
}
