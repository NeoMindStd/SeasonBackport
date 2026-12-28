using System;
using Comfort.Common;
using EFT;
using EFT.Vehicle.Vehicles;
using UnityEngine;
using Matrix4x4 = System.Numerics.Matrix4x4;
using Quaternion = System.Numerics.Quaternion;
using Vector3 = System.Numerics.Vector3;

namespace SPTushonka.SeasonBackport.Btr;

/// <summary>
///     Suspension of a BTR with the members that the game's <c>VehicleSuspension</c> lacks
/// </summary>
public class SuspensionBody(VehicleSuspension suspension)
{
    private const string LOCKED_LOCATION_ID = "TarkovStreets";
    private const float SUB_STEP = 1f / 120f;
    private const int MAX_SUB_STEPS = 8;
    private const float MAX_STEP_TIME = 0.0666666667f;
    private const float MAX_GAP = 0.25f;
    private const float MAX_ABSORBED_ANGLE_RAD = 0.17453292f;
    private const float MAX_ABSORBED_HEAVE = 0.5f;
    private const float MASS = 2000f;
    private const float PITCH_INERTIA = 10300f;
    private const float ROLL_INERTIA = 3100f;
    private const float CENTER_OF_MASS_X = 0f;
    private const float CENTER_OF_MASS_Z = -0.25f;
    private const float MAX_PITCH_RAD = 6f * Mathf.Deg2Rad;
    private const float MAX_ROLL_RAD = 6f * Mathf.Deg2Rad;
    private const float MAX_HEAVE = 0.35f;

    private readonly Spring[] _springs =
    [
        new(suspension.springFLeft.spring, 1f),
        new(suspension.springFRight.spring, 1f),
        new(suspension.springBLeft.spring, -1f),
        new(suspension.springBRight.spring, -1f),
    ];

    private Transform _body;
    private Vector3 _bodyBasePosition;
    private Quaternion _bodyBaseRotation;
    private float _heave;
    private float _pitch;
    private float _roll;
    private float _heaveVelocity;
    private float _pitchVelocity;
    private float _rollVelocity;
    private bool _pendingSimulating;
    private float _switchTimer;
    private bool _hasPreviousRoot;
    private Vector3 _previousRootPosition;
    private Quaternion _previousRootRotation;

    public bool IsSimulating { get; private set; }

    public float InertiaOffset { get; set; }

    public void Initialize(Transform body)
    {
        _body = body;
        _bodyBasePosition = body.localPosition.ToNumerics();
        _bodyBaseRotation = body.localRotation.ToNumerics();
        foreach (var spring in _springs)
        {
            spring.Local = body.InverseTransformPoint(spring.View.transform.position).ToNumerics();
            spring.View.CalculateBaseParams();
            spring.View.SuspensionForce = default;
        }

        if (suspension.parentBody != null)
        {
            suspension.parentBody.isKinematic = true;
            suspension.parentBody.useGravity = false;
        }
    }

    public Vector3 GetSpringLocalPosition(int index)
    {
        return _springs[index].Local;
    }

    public float GetSpringRayLength(int index)
    {
        var view = _springs[index].View;
        return view.maxLenght + view.wheelRadius;
    }

    public void UpdateDriveState(bool drives, bool stands, float switchTime, float deltaTime)
    {
        if (drives && !suspension.suspensionEnabled)
        {
            suspension.suspensionEnabled = true;
            RequestSimulating(true, switchTime);
        }
        else if (stands && suspension.suspensionEnabled)
        {
            suspension.suspensionEnabled = false;
            RequestSimulating(false, switchTime);
        }

        if (_switchTimer > 0f)
        {
            _switchTimer -= deltaTime;
            if (_switchTimer <= 0f)
            {
                SetSimulating(_pendingSimulating);
            }
        }
    }

    public Matrix4x4 GetBodyLocalMatrix()
    {
        var matrix = Matrix4x4.CreateFromQuaternion(BodyLocalRotation());
        matrix.Translation = BodyLocalPosition();
        return matrix;
    }

    public void Simulate(float deltaTime, in Matrix4x4 root, RaycastHit[] hits, Vector3[] castOrigins, bool hasHits)
    {
        if (!IsSimulating)
        {
            return;
        }

        var position = root.Translation;
        var rotation = UnityEngine.Quaternion.LookRotation(root.Forward.ToUnity(), root.Up.ToUnity()).ToNumerics();
        if (_hasPreviousRoot && deltaTime <= MAX_GAP)
        {
            AbsorbRootMotion(position, rotation, root.Up.Normalized);
        }
        else
        {
            _heaveVelocity = 0f;
            _pitchVelocity = 0f;
            _rollVelocity = 0f;
        }
        _previousRootPosition = position;
        _previousRootRotation = rotation;
        _hasPreviousRoot = true;

        if (hasHits && deltaTime <= MAX_GAP)
        {
            Integrate(deltaTime, root, hits, castOrigins);
        }
        ApplyLimits();
        if (float.IsNaN(_pitch) || float.IsNaN(_roll) || float.IsNaN(_heave))
        {
            ResetState();
        }
        _body.SetLocalPositionAndRotation(BodyLocalPosition().ToUnity(), BodyLocalRotation().ToUnity());
    }

    private void RequestSimulating(bool simulating, float switchTime)
    {
        if (Singleton<GameWorld>.Instance?.LocationId == LOCKED_LOCATION_ID)
        {
            return;
        }

        _pendingSimulating = simulating;
        _switchTimer = Math.Max(switchTime, float.Epsilon);
    }

    private void SetSimulating(bool simulating)
    {
        if (IsSimulating == simulating)
        {
            return;
        }

        IsSimulating = simulating;
        _hasPreviousRoot = false;
        _heaveVelocity = 0f;
        _pitchVelocity = 0f;
        _rollVelocity = 0f;
        if (!simulating)
        {
            foreach (var spring in _springs)
            {
                spring.View.SuspensionForce = default;
            }
        }
    }

    private void AbsorbRootMotion(Vector3 position, Quaternion rotation, Vector3 up)
    {
        var turn = Quaternion.Conjugate(rotation) * _previousRootRotation;
        var sign = turn.W < 0f ? -2f : 2f;
        var pitch = turn.X * sign;
        var roll = turn.Z * sign;
        var heave = Vector3.Dot(position - _previousRootPosition, up);
        if (Math.Abs(pitch) > MAX_ABSORBED_ANGLE_RAD || Math.Abs(roll) > MAX_ABSORBED_ANGLE_RAD || Math.Abs(heave) > MAX_ABSORBED_HEAVE)
        {
            return;
        }

        _pitch += pitch;
        _roll += roll;
        _heave -= heave;
        ApplyLimits();
    }

    private void ApplyLimits()
    {
        ClampAxis(ref _pitch, ref _pitchVelocity, MAX_PITCH_RAD);
        ClampAxis(ref _roll, ref _rollVelocity, MAX_ROLL_RAD);
        ClampAxis(ref _heave, ref _heaveVelocity, MAX_HEAVE);
    }

    private static void ClampAxis(ref float value, ref float velocity, float limit)
    {
        if (value > limit)
        {
            value = limit;
            velocity = Math.Min(velocity, 0f);
        }
        else if (value < -limit)
        {
            value = -limit;
            velocity = Math.Max(velocity, 0f);
        }
    }

    private void Integrate(float deltaTime, in Matrix4x4 root, RaycastHit[] hits, Vector3[] castOrigins)
    {
        var body = GetBodyLocalMatrix() * root;
        var up = body.Up.Normalized;
        for (var i = 0; i < _springs.Length; i++)
        {
            _springs[i].Prepare(hits[i], Vector3.Dot(up, Vector3.Transform(_springs[i].Local, body) - castOrigins[i]));
        }

        var weight = Vector3.Dot(Physics.gravity.ToNumerics(), up) * MASS;
        var steps = Math.Clamp((int)MathF.Ceiling(deltaTime / SUB_STEP), 1, MAX_SUB_STEPS);
        var step = Math.Min(deltaTime, MAX_STEP_TIME) / steps;
        var startHeave = _heave;
        var startPitch = _pitch;
        var startRoll = _roll;
        for (var i = 0; i < steps; i++)
        {
            var heave = _heave - startHeave;
            var pitch = _pitch - startPitch;
            var roll = _roll - startRoll;
            var force = weight;
            var pitchTorque = -CENTER_OF_MASS_Z * weight;
            var rollTorque = CENTER_OF_MASS_X * weight;
            foreach (var spring in _springs)
            {
                spring.Force = 0f;
                if (!spring.HasHit)
                {
                    continue;
                }

                var x = spring.Local.X;
                var z = spring.Local.Z;
                var length = spring.StartLength + heave - z * pitch + x * roll + InertiaOffset * spring.InertiaSign;
                var clamped = Math.Clamp(length, spring.MinLength, spring.MaxLength);
                spring.Force = (spring.RestLength - clamped) * spring.Stiffness;
                if (clamped == length)
                {
                    spring.Force -= (_heaveVelocity - z * _pitchVelocity + x * _rollVelocity) * spring.Damper;
                }
                force += spring.Force;
                pitchTorque -= spring.Force * z;
                rollTorque += spring.Force * x;
            }

            _heaveVelocity += force / MASS * step;
            _pitchVelocity += pitchTorque / PITCH_INERTIA * step;
            _rollVelocity += rollTorque / ROLL_INERTIA * step;
            _heave += _heaveVelocity * step;
            _pitch += _pitchVelocity * step;
            _roll += _rollVelocity * step;
            ApplyLimits();
        }

        foreach (var spring in _springs)
        {
            spring.View.SuspensionForce = (up * spring.Force).ToUnity();
        }
    }

    private void ResetState()
    {
        _heave = 0f;
        _pitch = 0f;
        _roll = 0f;
        _heaveVelocity = 0f;
        _pitchVelocity = 0f;
        _rollVelocity = 0f;
    }

    private Vector3 BodyLocalPosition()
    {
        return _bodyBasePosition + Vector3.Transform(new Vector3(0f, _heave, 0f), _bodyBaseRotation);
    }

    private Quaternion BodyLocalRotation()
    {
        return _bodyBaseRotation
            * Quaternion.CreateFromAxisAngle(Vector3.UnitX, _pitch)
            * Quaternion.CreateFromAxisAngle(Vector3.UnitZ, _roll);
    }

    private sealed class Spring(VehicleSuspensionSpring view, float inertiaSign)
    {
        public VehicleSuspensionSpring View { get; } = view;

        public float InertiaSign { get; } = inertiaSign;

        public Vector3 Local { get; set; }

        public bool HasHit { get; private set; }

        public float StartLength { get; private set; }

        public float MinLength { get; private set; }

        public float MaxLength { get; private set; }

        public float RestLength { get; private set; }

        public float Stiffness { get; private set; }

        public float Damper { get; private set; }

        public float Force { get; set; }

        public void Prepare(in RaycastHit hit, float upOffset)
        {
            HasHit = hit.m_Normal.ToNumerics().LengthSquared() > 0f;
            StartLength = hit.m_Distance - View.wheelRadius + upOffset;
            MinLength = View.minLenght;
            MaxLength = View.maxLenght;
            RestLength = View.restLenght;
            Stiffness = View.springStiffness;
            Damper = View.damperStiffness;
        }
    }
}
