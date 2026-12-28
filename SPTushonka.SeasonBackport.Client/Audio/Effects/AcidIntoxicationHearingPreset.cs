using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using System.Text.Json.Serialization;
using CommonAssets.Scripts.Audio;
using EFT;
using SPTushonka.SeasonBackport.AcidGas.Json;
using UnityEngine;

namespace Audio.Effects;

internal sealed record AcidIntoxicationHearingPreset(
    Dictionary<EHearingMixerParameter, float> Values,
    [property: JsonConverter(typeof(AcidCurveConverter))] AnimationCurve LowpassCurve,
    [property: JsonConverter(typeof(AcidCurveConverter))] AnimationCurve HighpassCurve,
    float HighpassResonance,
    float EchoLowpassFreq,
    float Intensity,
    float FadeInTime,
    float FadeOutTime,
    EAudioFadeType FadeInType,
    EAudioFadeType FadeOutType,
    float ApplyTime,
    string LoopClip,
    float LoopVolume,
    IntensityCueStorage CueStorage,
    ChanceCueSettings Cues
)
{
    public static AcidIntoxicationHearingPreset Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("AcidGas.hearing.json");
        return JsonSerializer.Deserialize<AcidIntoxicationHearingPreset>(stream, JsonSerializerOptions.Web);
    }
}
