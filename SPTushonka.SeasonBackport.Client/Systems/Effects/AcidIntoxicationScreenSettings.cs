using System.Text.Json.Serialization;
using SPTushonka.SeasonBackport.AcidGas.Json;
using UnityEngine;

namespace Systems.Effects;

internal sealed record AcidIntoxicationScreenSettings(
    AcidIntoxicationScreenValues Base,
    float FadeInTime,
    float FadeOutTime,
    [property: JsonConverter(typeof(AcidRangeConverter))] Vector2 PresetCooldown,
    float PresetChance,
    AcidIntoxicationScreenPreset[] Presets
);
