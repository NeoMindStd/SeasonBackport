using Audio.Effects;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine.Audio;

namespace SPTushonka.SeasonBackport.SoundMixer;

// The mixer of 1.4 keeps the highpass of the world closed until a hearing effect uses it
internal static class HearingHighpass
{
    private const string WetLevel = "HearingHighpassWet";
    private const float Open = 0f;
    private const float Closed = -80f;

    private static AudioMixer _mixer;
    private static Il2CppStructArray<bool> _applied;
    private static bool _isOpen;

    public static void Watch(AudioMixer mixer, Il2CppStructArray<bool> applied)
    {
        _mixer = mixer;
        _applied = applied;
        _isOpen = false;
    }

    public static void Close()
    {
        _isOpen = false;
        _mixer.SetFloat(WetLevel, Closed);
    }

    public static void Update()
    {
        var isOpen =
            _applied[(int)EHearingMixerParameter.WorldHighpassFreq] || _applied[(int)EHearingMixerParameter.WorldHighpassResonance];
        if (_isOpen != isOpen)
        {
            _isOpen = isOpen;
            _mixer.SetFloat(WetLevel, isOpen ? Open : Closed);
        }
    }
}
