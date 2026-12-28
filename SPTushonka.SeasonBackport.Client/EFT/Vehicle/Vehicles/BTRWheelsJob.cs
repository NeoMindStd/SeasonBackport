using System;
using SPTushonka.SeasonBackport.Btr;
using UnityEngine;
using Matrix4x4 = System.Numerics.Matrix4x4;
using Quaternion = System.Numerics.Quaternion;
using Vector3 = System.Numerics.Vector3;

namespace EFT.Vehicle.Vehicles;

/// <summary>
///     Moves the wheels of the BTR. The first <see cref="WheelCount"/> transforms are the wheels, the others their axes.
/// </summary>
public struct BTRWheelsJob
{
    private const float REFERENCE_FPS = 60f;

    public BTRWheelSetup[] Setups;
    public RaycastHit[] Hits;
    public BTRWheelState[] States;
    public Matrix4x4 BodyFromWorld;
    public int WheelCount;
    public int HitOffset;
    public bool HasHits;
    public bool RotateOn;
    public float DeltaTime;
    public float Distance;
    public float Curvature;
    public float Speed;

    public readonly void Execute(int index, Transform transform)
    {
        if (index < WheelCount)
        {
            ExecuteWheel(index, transform);
        }
        else
        {
            ExecuteSpin(index, transform);
        }
    }

    private readonly void ExecuteWheel(int index, Transform transform)
    {
        ref readonly var setup = ref Setups[index];
        ref var state = ref States[index];

        if (RotateOn && HasHits)
        {
            ref readonly var hit = ref Hits[index + HitOffset];
            if (hit.m_Normal.ToNumerics().LengthSquared() > 0f)
            {
                var inParent = Vector3.Transform(hit.m_Point.ToNumerics(), BodyFromWorld * setup.ParentFromBody);
                var height = inParent.Y + setup.HeightWheel;
                if (Math.Abs(setup.DefaultHeight - height) < setup.SnapThreshold)
                {
                    state.TargetHeight = Math.Max(setup.MinHeight, Math.Min(setup.MaxHeight, height));
                }
            }
        }

        var target = RotateOn ? state.TargetHeight : setup.DefaultHeight;
        state.Height += Blend(setup.HeightLerp) * (target + setup.HeightOffset - state.Height);

        if (setup.Steerable)
        {
            var steer = 0f;
            if (RotateOn)
            {
                steer = state.Steer;
                if (Speed >= setup.TurnSpeedThreshold)
                {
                    steer = MathF.Atan2(setup.LeverZ * Curvature, 1f - setup.LeverX * Curvature) * Mathf.Rad2Deg;
                    steer = Math.Max(-setup.MaxSteer, Math.Min(setup.MaxSteer, steer));
                }
            }
            state.Steer += Blend(setup.SteerLerp) * (steer - state.Steer);
        }

        var position = new Vector3(setup.BasePosition.X, state.Height, setup.BasePosition.Z);
        var rotation = Quaternion.CreateFromAxisAngle(setup.SteerAxis, state.Steer * Mathf.Deg2Rad) * setup.BaseRotation;
        transform.SetLocalPositionAndRotation(position.ToUnity(), rotation.ToUnity());
    }

    private readonly void ExecuteSpin(int index, Transform transform)
    {
        if (!RotateOn)
        {
            return;
        }

        ref readonly var setup = ref Setups[index - WheelCount];
        ref var state = ref States[index - WheelCount];
        state.Spin = (state.Spin - setup.SpinPerMeter * Distance) % 360f;
        var spin = Quaternion.CreateFromAxisAngle(Vector3.UnitX, state.Spin * Mathf.Deg2Rad);
        transform.localRotation = (setup.SpinBaseRotation * spin).ToUnity();
    }

    private readonly float Blend(float alpha)
    {
        return alpha >= 1f ? 1f : 1f - MathF.Pow(1f - alpha, DeltaTime * REFERENCE_FPS);
    }
}
