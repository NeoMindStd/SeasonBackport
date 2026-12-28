using UnityEngine;

namespace SPTushonka.SeasonBackport.AcidGas.Json;

internal sealed record AcidCurve(AcidCurveKey[] Keys, WrapMode PreWrapMode, WrapMode PostWrapMode) : IAcidValue<AnimationCurve>
{
    public AnimationCurve Create()
    {
        var curve = new AnimationCurve();
        foreach (var key in Keys)
        {
            curve.AddKey(new Keyframe(key.Time, key.Value, key.InTangent, key.OutTangent));
        }

        curve.preWrapMode = PreWrapMode;
        curve.postWrapMode = PostWrapMode;
        return curve;
    }
}

internal sealed record AcidCurveKey(float Time, float Value, float InTangent, float OutTangent);

internal sealed class AcidCurveConverter : AcidValueConverter<AcidCurve, AnimationCurve>;
