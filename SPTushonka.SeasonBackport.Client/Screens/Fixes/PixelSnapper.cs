using System;
using System.Collections.Generic;
using EFT.UI;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

public class PixelSnapper(IntPtr pointer) : MonoBehaviour(pointer)
{
    private const float Rounding = 0.51f;
    private const float Moved = 1e-10f;
    private const int NotSnapped = -1;

    private static readonly List<PixelSnapper> _snappers = [];
    private static Canvas.WillRenderCanvases _beforeRender;

    private PixelPerfectSpriteScaler _scaler;
    private RectTransform _rect;
    private RectTransform _parent;
    private Vector2 _offsetMin;
    private Vector2 _offsetMax;
    private Vector2 _position;
    private Vector2 _scale;
    private bool _rectChanged;
    private int _index = NotSnapped;

    public bool IsSnapped
    {
        get { return _index != NotSnapped; }
    }

    public void Init(PixelPerfectSpriteScaler scaler)
    {
        _scaler = scaler;
        _rect = scaler._rectTransform;
        _offsetMin = scaler._defaultOffsetMin;
        _offsetMax = scaler._defaultOffsetMax;
        Refresh();
    }

    public void OnEnable()
    {
        Refresh();
    }

    public void OnDisable()
    {
        SetSnapped(false);
    }

    public void OnRectTransformDimensionsChange()
    {
        _rectChanged = true;
    }

    public void OnTransformParentChanged()
    {
        RefreshAndUpdate();
    }

    public void OnCanvasHierarchyChanged()
    {
        RefreshAndUpdate();
    }

    public void Snap(Vector2 scale)
    {
        var parentRect = _parent.rect;
        Vector2 corner = _parent.TransformPoint(parentRect.position);
        var size = new Vector2(parentRect.width * scale.x, parentRect.height * scale.y);
        var min = RoundToPixels(corner + _offsetMin);
        var max = RoundToPixels(corner + size + _offsetMax);

        // A frame thinner than a pixel stays visible
        var smallestWidth = Mathf.Min(Mathf.Floor(size.x + _offsetMax.x - _offsetMin.x + Rounding), 1f);
        var smallestHeight = Mathf.Min(Mathf.Floor(size.y + _offsetMax.y - _offsetMin.y + Rounding), 1f);
        var sizeDelta = new Vector2(
            Mathf.Max(max.x - min.x, smallestWidth) / scale.x - parentRect.width,
            Mathf.Max(max.y - min.y, smallestHeight) / scale.y - parentRect.height
        );
        _rect.sizeDelta = sizeDelta;

        var pivot = _rect.pivot;
        _rect.anchoredPosition = new Vector2(
            sizeDelta.x * pivot.x + (min.x - corner.x) / scale.x,
            sizeDelta.y * pivot.y + (min.y - corner.y) / scale.y
        );

        var matrix = _rect.localToWorldMatrix;
        _position = new Vector2(matrix.m03, matrix.m13);
        _scale = new Vector2(matrix.m00, matrix.m11);
        _rectChanged = false;
    }

    private void RefreshAndUpdate()
    {
        if (Refresh() && _scaler != null)
        {
            FrameScale.Update(_scaler, this);
        }
    }

    private bool Refresh()
    {
        var snapped = isActiveAndEnabled && CanSnap();
        if (snapped == IsSnapped)
        {
            return false;
        }

        SetSnapped(snapped);
        return isActiveAndEnabled;
    }

    private bool CanSnap()
    {
        if (_scaler == null || !_scaler.enabled)
        {
            return false;
        }

        _parent = _rect.parent == null ? null : _rect.parent.TryCast<RectTransform>();
        var canvas = _scaler._image.canvas;
        return _parent != null && canvas != null && canvas.rootCanvas.renderMode == RenderMode.ScreenSpaceOverlay;
    }

    private void SetSnapped(bool snapped)
    {
        if (snapped == IsSnapped)
        {
            return;
        }

        if (snapped)
        {
            if (_snappers.Count == 0)
            {
                _beforeRender ??= new Action(SnapMoved);
                Canvas.add_willRenderCanvases(_beforeRender);
            }

            _index = _snappers.Count;
            _snappers.Add(this);
            _rectChanged = true;
            return;
        }

        var last = _snappers[^1];
        _snappers[_index] = last;
        last._index = _index;
        _snappers.RemoveAt(_snappers.Count - 1);
        _index = NotSnapped;
        if (_snappers.Count == 0)
        {
            Canvas.remove_willRenderCanvases(_beforeRender);
        }
    }

    private static void SnapMoved()
    {
        for (var i = _snappers.Count - 1; i >= 0; i--)
        {
            var snapper = _snappers[i];
            if (snapper._rectChanged || snapper.HasMoved())
            {
                FrameScale.Update(snapper._scaler, snapper);
            }
        }
    }

    private bool HasMoved()
    {
        var matrix = _rect.localToWorldMatrix;
        var x = matrix.m03 - _position.x;
        var y = matrix.m13 - _position.y;
        var width = matrix.m00 - _scale.x;
        var height = matrix.m11 - _scale.y;
        return x * x + y * y >= Moved || width * width + height * height >= Moved;
    }

    private static Vector2 RoundToPixels(Vector2 point)
    {
        return new Vector2(Mathf.Ceil(point.x - Rounding), Mathf.Floor(point.y + Rounding));
    }
}
