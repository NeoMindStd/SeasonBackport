using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace EFT;

public class PhantomEyes(IntPtr pointer) : MonoBehaviour(pointer)
{
    private const float FadeInDuration = 0.35f;
    private const float FadeOutDuration = 0.5f;

    private static readonly int ColorId = Shader.PropertyToID("_Color");
    private static readonly int EmissionColorId = Shader.PropertyToID("_EmissionColor");

    private readonly Vector2 _visibleDurationRange = new(0.2f, 1f);
    private readonly Vector2 _periodRange = new(10f, 20f);

    private Transform[] _eyes;
    private Renderer[] _renderers;
    private Vector3[] _baseScales;
    private Color[] _baseColors;
    private Color[] _baseEmissionColors;
    private MaterialPropertyBlock _propertyBlock;
    private bool _visible;
    private float _nextShowTime;
    private float _showTime;
    private float _visibleDuration;

    private void Awake()
    {
        var count = transform.childCount;
        _eyes = new Transform[count];
        _renderers = new Renderer[count];
        _baseScales = new Vector3[count];
        _baseColors = new Color[count];
        _baseEmissionColors = new Color[count];
        _propertyBlock = new MaterialPropertyBlock();
        for (var i = 0; i < count; i++)
        {
            _eyes[i] = transform.GetChild(i);
            _baseScales[i] = _eyes[i].localScale;

            var eyeRenderer = _eyes[i].GetComponent<Renderer>();
            var material = eyeRenderer == null ? null : eyeRenderer.sharedMaterial;
            if (material != null && material.HasProperty(ColorId) && material.HasProperty(EmissionColorId))
            {
                _renderers[i] = eyeRenderer;
                _baseColors[i] = material.GetColor(ColorId);
                _baseEmissionColors[i] = material.GetColor(EmissionColorId);
            }
        }
    }

    private void OnEnable()
    {
        SetEyesVisible(false);
        _nextShowTime = Time.time + Random.Range(0f, _periodRange.y);
    }

    private void OnDisable()
    {
        SetEyesVisible(false);
    }

    private void Update()
    {
        var now = Time.time;
        if (_visible)
        {
            UpdateFade(now - _showTime);
            return;
        }

        if (_nextShowTime > now)
        {
            return;
        }

        _showTime = now;
        _visibleDuration = Random.Range(_visibleDurationRange.x, _visibleDurationRange.y);
        var period = Random.Range(_periodRange.x, _periodRange.y);
        _nextShowTime = now + Math.Max(period, _visibleDuration + FadeInDuration + FadeOutDuration);
        SetEyesVisible(true);
        UpdateFade(0f);
    }

    private void UpdateFade(float elapsed)
    {
        if (elapsed < FadeInDuration)
        {
            SetIntensity(elapsed / FadeInDuration);
            return;
        }

        elapsed -= FadeInDuration + _visibleDuration;
        if (elapsed <= 0f)
        {
            SetIntensity(1f);
        }
        else if (elapsed < FadeOutDuration)
        {
            SetIntensity(1f - elapsed / FadeOutDuration);
        }
        else
        {
            SetEyesVisible(false);
        }
    }

    private void SetIntensity(float intensity)
    {
        var value = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(intensity));
        for (var i = 0; i < _eyes.Length; i++)
        {
            _eyes[i].localScale = _baseScales[i] * value;
            if (_renderers[i] == null)
            {
                continue;
            }

            if (value >= 1f)
            {
                _renderers[i].SetPropertyBlock(null);
                continue;
            }

            _propertyBlock.SetColor(ColorId, _baseColors[i] * value);
            _propertyBlock.SetColor(EmissionColorId, _baseEmissionColors[i] * value);
            _renderers[i].SetPropertyBlock(_propertyBlock);
        }
    }

    private void SetEyesVisible(bool visible)
    {
        _visible = visible;
        foreach (var eye in _eyes)
        {
            eye.gameObject.SetActive(visible);
        }
    }
}
