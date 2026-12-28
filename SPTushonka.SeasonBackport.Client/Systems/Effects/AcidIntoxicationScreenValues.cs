using System.Text.Json.Serialization;
using SPTushonka.SeasonBackport.AcidGas.Json;
using UnityEngine;

namespace Systems.Effects;

internal readonly record struct AcidIntoxicationScreenValues(
    float Weight,
    float DoubleVision,
    float RadialBlur,
    float Contrast,
    float Saturation,
    float HueShift,
    float Temperature,
    float Tint,
    [property: JsonConverter(typeof(AcidColorConverter))] Color ColorFilter
);
