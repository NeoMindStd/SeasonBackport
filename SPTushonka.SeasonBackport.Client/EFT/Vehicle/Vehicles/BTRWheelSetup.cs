using System.Numerics;

namespace EFT.Vehicle.Vehicles;

public struct BTRWheelSetup
{
    public Matrix4x4 ParentFromBody;
    public Vector3 BasePosition;
    public Quaternion BaseRotation;
    public Quaternion SpinBaseRotation;
    public Vector3 SteerAxis;
    public float DefaultHeight;
    public float HeightWheel;
    public float HeightOffset;
    public float MinHeight;
    public float MaxHeight;
    public float SnapThreshold;
    public float HeightLerp;
    public float SpinPerMeter;
    public float LeverX;
    public float LeverZ;
    public float MaxSteer;
    public float SteerLerp;
    public float TurnSpeedThreshold;
    public bool Steerable;
}
