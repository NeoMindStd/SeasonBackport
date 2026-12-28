using SPTushonka.SeasonBackport.AcidGas.Screen;
using UnityEngine;

namespace Systems.Effects;

internal sealed class AcidIntoxicationScreenEffect(AcidIntoxicationScreenSettings settings, Transform parent)
{
    private readonly AcidColorVolume _colors = new(parent);
    private AcidIntoxicationScreenPreset _activePreset;
    private float _presetTime;
    private float _cooldown;
    private float _weight;
    private bool _visible;

    public AcidImageEffects Images { get; } = new();

    public void Show()
    {
        if (_weight <= 0f)
        {
            RestartCooldown();
        }

        _visible = true;
    }

    public void Hide()
    {
        _visible = false;
    }

    public void Tick(float deltaTime)
    {
        if (!_visible && _weight <= 0f)
        {
            return;
        }

        UpdateWeight(deltaTime);
        if (_weight <= 0f)
        {
            _activePreset = null;
        }
        else
        {
            UpdatePreset(deltaTime);
        }

        Apply();
    }

    public void Stop()
    {
        _colors.Remove();
    }

    private void UpdateWeight(float deltaTime)
    {
        var target = _visible ? 1f : 0f;
        var time = _visible ? settings.FadeInTime : settings.FadeOutTime;
        _weight = time > 0f ? Mathf.MoveTowards(_weight, target, deltaTime / time) : target;
    }

    private void UpdatePreset(float deltaTime)
    {
        if (_activePreset != null)
        {
            _presetTime += deltaTime;
            if (_presetTime >= _activePreset.Duration)
            {
                _activePreset = null;
                RestartCooldown();
            }

            return;
        }

        var presets = settings.Presets;
        if (!_visible || _weight < 1f || presets.Length == 0)
        {
            return;
        }

        _cooldown -= deltaTime;
        if (_cooldown > 0f)
        {
            return;
        }

        if (Random.value >= settings.PresetChance)
        {
            RestartCooldown();
            return;
        }

        _activePreset = presets[Random.Range(0, presets.Length)];
        _presetTime = 0f;
    }

    private void RestartCooldown()
    {
        _cooldown = Random.Range(settings.PresetCooldown.x, settings.PresetCooldown.y);
    }

    private void Apply()
    {
        var values = settings.Base;
        if (_activePreset != null)
        {
            var progress = Mathf.Clamp01(_presetTime / _activePreset.Duration);
            values = Blend(values, _activePreset, progress, PresetBlend(_activePreset, progress));
        }

        var weight = Mathf.Clamp01(_weight * settings.Base.Weight);
        _colors.Set(values, weight);
        Images.Set(values, weight);
    }

    private static float PresetBlend(AcidIntoxicationScreenPreset preset, float progress)
    {
        var fadeIn = preset.BlendIn > 0f ? progress / preset.BlendIn : 1f;
        var fadeOut = preset.BlendOut > 0f ? (1f - progress) / preset.BlendOut : 1f;
        return Mathf.SmoothStep(0f, 1f, Mathf.Min(fadeIn, fadeOut));
    }

    private static AcidIntoxicationScreenValues Blend(
        AcidIntoxicationScreenValues from,
        AcidIntoxicationScreenPreset preset,
        float progress,
        float share
    )
    {
        return new AcidIntoxicationScreenValues(
            from.Weight,
            Mathf.Lerp(from.DoubleVision, preset.DoubleVision.Evaluate(progress), share),
            Mathf.Lerp(from.RadialBlur, preset.RadialBlur.Evaluate(progress), share),
            Mathf.Lerp(from.Contrast, preset.Contrast.Evaluate(progress), share),
            Mathf.Lerp(from.Saturation, preset.Saturation.Evaluate(progress), share),
            Mathf.Lerp(from.HueShift, preset.HueShift.Evaluate(progress), share),
            Mathf.Lerp(from.Temperature, preset.Temperature.Evaluate(progress), share),
            Mathf.Lerp(from.Tint, preset.Tint.Evaluate(progress), share),
            Color.Lerp(from.ColorFilter, preset.ColorFilter.Evaluate(progress), share)
        );
    }
}
