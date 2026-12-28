using EFT;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Inertia;

internal static class MotionPreservation
{
    private const float ReferenceFrameRate = 60f;

    public static float GetFactor(float preservation, float deltaTime)
    {
        return Mathf.Pow(preservation, deltaTime * ReferenceFrameRate);
    }

    public static Vector3 Blend(MovementContext context, Vector3 motion, float deltaTime, float preservation)
    {
        return Vector3.Lerp(motion, context.LastBlendMotionDelta * deltaTime, GetFactor(preservation, deltaTime));
    }
}
