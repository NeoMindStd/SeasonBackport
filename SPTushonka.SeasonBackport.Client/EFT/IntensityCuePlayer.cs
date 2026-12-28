using System.Collections.Generic;
using SPTushonka.SeasonBackport.Bundles;
using UnityEngine;

namespace EFT;

internal sealed class IntensityCuePlayer(IntensityCueStorage storage, RetainedBundle bundle)
{
    private readonly List<AudioHandle> _activeHandles = [];
    private IntensityCueEntry _previous;

    public bool TryPlay(int intensity, float volume, out float duration)
    {
        duration = 0f;
        var entry = storage.Pick(intensity, _previous);
        if (entry == null)
        {
            return false;
        }

        var audio = MonoBehaviourSingleton<BetterAudio>.Instance;
        var bank = bundle.Get<SoundBank>(entry.Bank);
        var clip = bank.PickSingleClip(0);
        var handle = new SpatialAudioBuilder(audio, clip, (int)bank.Rolloff)
            .At(GetPosition(audio.ListenerTransform, entry))
            .InGroup(bank.SourceType)
            .WithMixerGroup(audio.BypassMixer)
            .WithVolume(bank.RandomVolume * volume)
            .WithPitch(bank.RandomPitch)
            .WithOcclusion(false)
            .WithReverb()
            .Start();
        if (!handle.IsValid)
        {
            return false;
        }

        _activeHandles.RemoveAll(known => !known.IsValid);
        _activeHandles.Add(handle);
        _previous = entry;
        duration = clip.length;
        return true;
    }

    public void StopAll(float fadeDuration)
    {
        foreach (var handle in _activeHandles)
        {
            handle.Stop(fadeDuration);
        }

        _activeHandles.Clear();
    }

    private static Vector3 GetPosition(Transform listener, IntensityCueEntry entry)
    {
        var forward = Vector3.ProjectOnPlane(listener.forward, Vector3.up);
        if (forward == Vector3.zero)
        {
            forward = Vector3.forward;
        }

        var angle = Random.Range(entry.AngleRange.x, entry.AngleRange.y);
        var distance = Random.Range(entry.DistanceRange.x, entry.DistanceRange.y);
        return listener.position + Quaternion.Euler(0f, angle, 0f) * forward.normalized * distance;
    }
}
