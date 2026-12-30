using System;
using UnityEngine;
using Random = UnityEngine.Random;

namespace CommonAssets.Scripts.Audio;

internal sealed class ChanceCueScheduler(ChanceCueSettings settings)
{
    private const int MaxSimultaneousSounds = 2;

    private readonly float[] _voiceFreeAt = new float[MaxSimultaneousSounds];
    private float[] _schedule = [];
    private float _elapsed;
    private float _currentChance = settings.Chance;
    private int _nextSoundIndex;
    private int _activations;
    private bool _hearing;

    public void Tick(float deltaTime, IChanceCueTarget target)
    {
        _elapsed += deltaTime;
        if (!_hearing && !TryBeginHearing())
        {
            return;
        }

        TryStartDueSounds(target);
        if (_elapsed >= settings.HearDurationSeconds)
        {
            Interrupt();
            _currentChance = settings.Chance;
            _activations++;
        }
    }

    public void Interrupt()
    {
        _hearing = false;
        _elapsed = 0f;
        _nextSoundIndex = _schedule.Length;
    }

    public void Reset()
    {
        Interrupt();
        _currentChance = settings.Chance;
        _activations = 0;
    }

    private bool TryBeginHearing()
    {
        if (_elapsed < settings.CheckIntervalSeconds)
        {
            return false;
        }

        _elapsed = 0f;
        if (Random.value >= _currentChance)
        {
            _currentChance = Mathf.Min(1f, _currentChance + settings.ChanceIncrease);
            return false;
        }

        _hearing = true;
        _nextSoundIndex = 0;
        Array.Clear(_voiceFreeAt);

        _schedule = new float[Random.Range(settings.MinSounds, settings.MaxSounds + 1)];
        var step = settings.HearDurationSeconds / _schedule.Length;
        for (var i = 0; i < _schedule.Length; i++)
        {
            _schedule[i] = i * step + Random.Range(0f, step * 0.5f);
        }

        return true;
    }

    private void TryStartDueSounds(IChanceCueTarget target)
    {
        while (_nextSoundIndex < _schedule.Length && _schedule[_nextSoundIndex] <= _elapsed)
        {
            var voice = FindFreeVoice();
            if (voice < 0 || !target.TryPlayCue(_activations, settings.Volume, out var duration))
            {
                return;
            }

            _voiceFreeAt[voice] = _elapsed + duration;
            _nextSoundIndex++;
        }
    }

    private int FindFreeVoice()
    {
        for (var i = 0; i < _voiceFreeAt.Length; i++)
        {
            if (_elapsed >= _voiceFreeAt[i])
            {
                return i;
            }
        }

        return -1;
    }
}
