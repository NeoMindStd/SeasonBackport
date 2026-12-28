using UnityEngine;

namespace SPTushonka.SeasonBackport.AcidGas.Json;

internal sealed record AcidRange(float X, float Y) : IAcidValue<Vector2>
{
    public Vector2 Create()
    {
        return new Vector2(X, Y);
    }
}

internal sealed class AcidRangeConverter : AcidValueConverter<AcidRange, Vector2>;
