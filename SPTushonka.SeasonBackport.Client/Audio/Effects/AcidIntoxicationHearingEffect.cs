using System.Collections.Generic;
using CommonAssets.Scripts.Audio;
using EFT;
using EFT.HealthSystem;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.SeasonBackport.Bundles;
using SPTushonka.SeasonBackport.SoundMixer.Patches;
using UnityEngine;

namespace Audio.Effects;

internal sealed class AcidIntoxicationHearingEffect : IChanceCueTarget
{
    private const string BundleKey = "backport14/acid_intoxication.bundle";
    private const float CuesStopFade = 0.5f;

    private readonly AcidIntoxicationHearingPreset _preset = AcidIntoxicationHearingPreset.Load();
    private readonly RetainedBundle _bundle = new(BundleKey);
    private readonly LoopedSound _loop = new();
    private readonly HearingMixerValue _lowpass;
    private readonly HearingMixerValue _highpass;
    private readonly HearingEffect _effect;
    private readonly ChanceCueScheduler _scheduler;
    private readonly IntensityCuePlayer _cues;
    private AudioClip _loopClip;
    private float _elapsed;
    private bool _hasSounds;

    public AcidIntoxicationHearingEffect()
    {
        _scheduler = new ChanceCueScheduler(_preset.Cues);
        _cues = new IntensityCuePlayer(_preset.CueStorage, _bundle);
        _lowpass = CreateValue(EHearingMixerParameter.WorldLowpassFreq, _preset.LowpassCurve.Evaluate(0f));
        _highpass = CreateValue(EHearingMixerParameter.WorldHighpassFreq, _preset.HighpassCurve.Evaluate(0f));

        List<HearingMixerValue> values =
        [
            _lowpass,
            _highpass,
            CreateValue(EHearingMixerParameter.WorldHighpassResonance, _preset.HighpassResonance),
            CreateValue(HearingControllerPatch.EchoLowpassFreq, _preset.EchoLowpassFreq),
        ];
        foreach (var (parameter, value) in _preset.Values)
        {
            values.Add(CreateValue(parameter, value));
        }

        _effect = new HearingEffect(
            new HearingPreset { _values = new Il2CppReferenceArray<HearingMixerValue>([.. values]) },
            new EffectsSettings.HearingFadeSettings
            {
                Intensity = _preset.Intensity,
                FadeInTime = _preset.FadeInTime,
                FadeOutTime = _preset.FadeOutTime,
                FadeInType = _preset.FadeInType,
                FadeOutType = _preset.FadeOutType,
            }
        );
    }

    public void Enable()
    {
        if (_effect.Strength <= 0f)
        {
            _elapsed = 0f;
            _scheduler.Reset();
        }

        _effect.Enable();
    }

    public void Disable()
    {
        _effect.Disable();
        _scheduler.Interrupt();
    }

    public void Tick(float deltaTime)
    {
        if (_effect.IsEnabled)
        {
            _elapsed += deltaTime;
            var progress = Mathf.Clamp01(_elapsed / _preset.ApplyTime);
            _lowpass._value = _preset.LowpassCurve.Evaluate(progress);
            _highpass._value = _preset.HighpassCurve.Evaluate(progress);
        }
        else if (_effect.Strength <= 0f)
        {
            StopSounds();
            return;
        }

        if (!_hasSounds && !_bundle.IsLoaded)
        {
            return;
        }

        _hasSounds = true;
        if (_effect.IsEnabled)
        {
            _scheduler.Tick(deltaTime, this);
        }

        UpdateLoop();
    }

    public void Stop()
    {
        _effect.Stop();
        StopSounds();
        _bundle.Release();
    }

    public bool TryPlayCue(int activations, float volume, out float duration)
    {
        return _cues.TryPlay(activations, _effect.Strength * volume, out duration);
    }

    private static HearingMixerValue CreateValue(EHearingMixerParameter parameter, float value)
    {
        return new HearingMixerValue { _parameter = parameter, _value = value };
    }

    private void UpdateLoop()
    {
        var volume = _effect.Strength * _preset.LoopVolume;
        if (_loop.IsPlaying)
        {
            _loop.SetVolume(volume);
        }
        else if (_effect.IsEnabled && volume > 0f)
        {
            _loopClip ??= _bundle.Get<AudioClip>(_preset.LoopClip);
            _loop.Play(_loopClip, volume, 1f);
        }
    }

    private void StopSounds()
    {
        if (_hasSounds)
        {
            _hasSounds = false;
            _loop.Stop(0f);
            _cues.StopAll(CuesStopFade);
        }
    }
}
