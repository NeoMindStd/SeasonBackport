using UnityEngine;

namespace SPTushonka.SeasonBackport.AcidGas.Json;

internal sealed record AcidColor(float R, float G, float B, float A) : IAcidValue<Color>
{
    public Color Create()
    {
        return new Color(R, G, B, A);
    }
}

internal sealed class AcidColorConverter : AcidValueConverter<AcidColor, Color>;
