using System;
using SPTushonka.SeasonBackport.Screens.Passes;
using UnityEngine;
using UnityEngine.EventSystems;
using CancellationToken = Il2CppSystem.Threading.CancellationToken;

namespace EFT.UI;

public class HoverTooltipAreaBattlepass(IntPtr pointer) : HoverTooltipAreaBase(pointer), IPointerEnterHandler, IPointerExitHandler
{
    private const float NoWidthLimit = -1f;

    private string _message = string.Empty;
    private float _delay;
    private bool _limitTooltipWidth = true;
    private bool _customOffset;
    private Vector2 _offset;
    private Il2CppSystem.Func<string> _messageGetter;
    private SimpleTooltip_SeasonBattlePass _tooltip;
    private bool _rawText;
    private CancellationToken _cancellationToken;

    private string RawMessage
    {
        get { return _messageGetter?.Invoke() ?? _message; }
    }

    private bool Active
    {
        get { return _cancellationToken != null && _cancellationToken.CanBeCanceled && !_cancellationToken.IsCancellationRequested; }
    }

    public static HoverTooltipAreaBattlepass Replace(HoverTooltipArea area)
    {
        var owner = area.gameObject.AddComponent<HoverTooltipAreaBattlepass>();
        owner._message = area._message;
        owner._delay = area._delay;
        owner._limitTooltipWidth = area._limitTooltipWidth;
        owner._customOffset = area._customOffset;
        owner._offset = area._offset;
        Destroy(area);
        return owner;
    }

    public void Awake()
    {
        _tooltip = SeasonTooltip.Get();
    }

    public override void SetMessageText(string text, bool rawText = false)
    {
        _message = text;
        _messageGetter = null;
        _rawText = rawText;
        if (Active)
        {
            Show();
        }
    }

    public override void SetMessageText(Il2CppSystem.Func<string> textGetter)
    {
        _message = string.Empty;
        _rawText = true;
        _messageGetter = textGetter;
        if (Active)
        {
            Show();
        }
    }

    public void OnPointerEnter(PointerEventData eventData)
    {
        if (!string.IsNullOrEmpty(RawMessage))
        {
            Show();
        }
    }

    public void OnPointerExit(PointerEventData eventData)
    {
        Close();
    }

    public void OnApplicationFocus(bool inFocus)
    {
        Close();
    }

    public void OnDisable()
    {
        Close();
    }

    private void Show()
    {
        var text = _rawText ? RawMessage : RawMessage.Localized();
        var offset = _customOffset ? new Il2CppSystem.Nullable<Vector2>(_offset) : null;
        var width = _limitTooltipWidth ? null : new Il2CppSystem.Nullable<float>(NoWidthLimit);
        _cancellationToken = _tooltip.Show(text, offset, _delay, width);
    }

    private void Close()
    {
        if (Active && _tooltip != null && _tooltip.Displayed)
        {
            _tooltip.Close();
        }

        _cancellationToken = null;
    }
}
