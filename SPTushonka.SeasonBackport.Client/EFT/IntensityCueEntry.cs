using System.Text.Json.Serialization;
using SPTushonka.SeasonBackport.AcidGas.Json;
using UnityEngine;

namespace EFT;

internal sealed record IntensityCueEntry(
    string Bank,
    [property: JsonConverter(typeof(AcidRangeConverter))] Vector2 AngleRange,
    [property: JsonConverter(typeof(AcidRangeConverter))] Vector2 DistanceRange
);
