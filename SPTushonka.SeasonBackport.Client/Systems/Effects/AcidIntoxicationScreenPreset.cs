using System.Text.Json.Serialization;
using SPTushonka.SeasonBackport.AcidGas.Json;
using UnityEngine;

namespace Systems.Effects;

internal sealed record AcidIntoxicationScreenPreset(
    float Duration,
    float BlendIn,
    float BlendOut,
    [property: JsonConverter(typeof(AcidCurveConverter))] AnimationCurve DoubleVision,
    [property: JsonConverter(typeof(AcidCurveConverter))] AnimationCurve RadialBlur,
    [property: JsonConverter(typeof(AcidCurveConverter))] AnimationCurve Contrast,
    [property: JsonConverter(typeof(AcidCurveConverter))] AnimationCurve Saturation,
    [property: JsonConverter(typeof(AcidCurveConverter))] AnimationCurve HueShift,
    [property: JsonConverter(typeof(AcidCurveConverter))] AnimationCurve Temperature,
    [property: JsonConverter(typeof(AcidCurveConverter))] AnimationCurve Tint,
    [property: JsonConverter(typeof(AcidGradientConverter))] Gradient ColorFilter
);
