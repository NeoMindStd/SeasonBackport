using System.Collections.Generic;
using UnityEngine;

namespace EFT.AmmoEffectsSystem;

public class AmmoEffectCurve
{
    public List<AmmoEffectCurveKey> Keys = [];

    public AnimationCurve ToAnimationCurve()
    {
        var curve = new AnimationCurve();
        if (Keys != null)
        {
            foreach (var key in Keys)
            {
                curve.AddKey(new Keyframe(key.Time, key.Value, key.InTangent, key.OutTangent));
            }
        }

        return curve;
    }
}
