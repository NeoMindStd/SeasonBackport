using System;
using System.Collections.Generic;
using EFT.CameraControl;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.SeasonBackport.Btr;
using UnityEngine;
using Matrix4x4 = System.Numerics.Matrix4x4;
using Vector3 = System.Numerics.Vector3;

namespace EFT.Vehicle.Vehicles;

/// <summary>
///     Drives the body and the eight wheels of the BTR
/// </summary>
public class BTRChassis : IDisposable
{
    private const float NEAR_DISTANCE = 60f;
    private const float MID_DISTANCE = 150f;
    private const int MID_INTERVAL = 3;
    private const int FAR_INTERVAL = 6;
    private const float CULL_RADIUS = 6f;
    private const float CHECKER_RAY_LENGTH = 2f;
    private const float MOVE_SPEED_SQR = 0.15f;
    private const float MAX_GAP = 0.25f;
    private const float MAX_CURVATURE = 0.35f;
    private const float CURVATURE_SHARPNESS = 8f;
    private const float MIN_CURVATURE_DISTANCE = 0.0005f;
    private const int IDLE_TICKS_TO_SLEEP = 120;
    private const int MAX_HITS_PER_RAY = 4;
    private const int SPRINGS = 4;

    private readonly Transform _root;
    private readonly SuspensionBody _suspension;
    private readonly VehicleWheelsBase[] _wheels;
    private readonly int _wheelCount;
    private readonly BTRWheelSetup[] _setups;
    private readonly BTRWheelState[] _states;
    private readonly Vector3[] _checkerLocal;
    private readonly Vector3[] _springCastOrigins = new Vector3[SPRINGS];
    private readonly Il2CppStructArray<BoundingSphere> _spheres = new(1);
    private readonly int _layerMask;
    private readonly Il2CppStructArray<RaycastHit> _rayHits = new(MAX_HITS_PER_RAY);
    private readonly RaycastHit[] _rawHits;
    private readonly RaycastHit[] _hits;
    private readonly HashSet<ulong> _ignoredColliders = [];
    private readonly Transform[] _transforms;

    private CullingGroup _cullingGroup;
    private Camera _cullingCamera;
    private float _accumulatedTime;
    private int _frameCounter;
    private int _idleTicks;
    private bool _hasPrevious;
    private Vector3 _previousPosition;
    private float _previousYaw;
    private float _curvature;
    private bool _hasSpringHits;
    private bool _disposed;

    public BTRChassis(Transform root, Transform body, SuspensionBody suspension, VehicleWheelsBase[] wheels, bool[] steerable)
    {
        _root = root;
        _suspension = suspension;
        _wheels = wheels;
        _wheelCount = wheels.Length;
        _setups = new BTRWheelSetup[_wheelCount];
        _states = new BTRWheelState[_wheelCount];
        _checkerLocal = new Vector3[_wheelCount];
        _hits = new RaycastHit[SPRINGS + _wheelCount];
        _rawHits = new RaycastHit[_hits.Length * MAX_HITS_PER_RAY];
        _transforms = new Transform[_wheelCount * 2];
        _layerMask = EFTHardSettings.Instance.MOVEMENT_MASK;
        _spheres[0] = new BoundingSphere(root.position, CULL_RADIUS);
        _suspension.Initialize(body);

        foreach (var collider in root.GetComponentsInChildren<Collider>(true))
        {
            _ignoredColliders.Add(collider.GetEntityId().m_rawData);
        }

        var bodyToWorld = body.localToWorldMatrix.ToNumerics();
        var fixedLeverSum = 0f;
        var fixedWheels = 0;
        for (var i = 0; i < _wheelCount; i++)
        {
            var wheel = wheels[i];
            var transform = wheel.transform;
            var parent = transform.parent;
            var checker = wheel.surfaceChecker != null ? wheel.surfaceChecker : transform;
            var lever = root.InverseTransformPoint(transform.position);
            _checkerLocal[i] = body.InverseTransformPoint(checker.position).ToNumerics();
            if (!steerable[i])
            {
                fixedLeverSum += lever.z;
                fixedWheels++;
            }

            var position = transform.localPosition.ToNumerics();
            _setups[i] = new BTRWheelSetup
            {
                ParentFromBody = bodyToWorld * parent.worldToLocalMatrix.ToNumerics(),
                BasePosition = position,
                BaseRotation = transform.localRotation.ToNumerics(),
                SpinBaseRotation = wheel.horizontalAxis.localRotation.ToNumerics(),
                SteerAxis = parent.InverseTransformDirection(body.up).ToNumerics().Normalized,
                DefaultHeight = position.Y,
                LeverX = lever.x,
                LeverZ = lever.z,
                Steerable = steerable[i],
            };
            _states[i] = new BTRWheelState { Height = position.Y, TargetHeight = position.Y };
            _transforms[i] = transform;
            _transforms[_wheelCount + i] = wheel.horizontalAxis;
        }

        var fixedLever = fixedWheels > 0 ? fixedLeverSum / fixedWheels : fixedLeverSum;
        for (var i = 0; i < _wheelCount; i++)
        {
            _setups[i].LeverZ -= fixedLever;
        }

        ApplyWheelSettings();
    }

    public void ApplyWheelSettings()
    {
        if (_disposed)
        {
            return;
        }

        for (var i = 0; i < _wheelCount; i++)
        {
            var wheel = _wheels[i];
            ref var setup = ref _setups[i];
            setup.HeightWheel = wheel.heightWheel;
            setup.HeightOffset = wheel.heightOffset;
            setup.MinHeight = wheel.heightMinPosLimit;
            setup.MaxHeight = wheel.heightMaxPosLimit;
            setup.SnapThreshold = wheel.snapDeltaThreshold;
            setup.HeightLerp = wheel.lerpToTargetHeight;
            setup.SpinPerMeter = wheel.diameterWheel;
            setup.MaxSteer = wheel.maxTurnAngle;
            setup.SteerLerp = wheel.lerpTurn;
            setup.TurnSpeedThreshold = wheel.turnSpeedTrashHold;
        }

        _idleTicks = 0;
    }

    public void Tick(bool moving, float speed, float inertia)
    {
        if (_disposed)
        {
            return;
        }

        _accumulatedTime += Time.deltaTime;
        if (!ShouldUpdate())
        {
            return;
        }

        var deltaTime = _accumulatedTime;
        _accumulatedTime = 0f;

        var root = _root.localToWorldMatrix.ToNumerics();
        var forward = root.Forward.Normalized;
        var yaw = MathF.Atan2(forward.X, forward.Z);
        var position = root.Translation;
        var distance = 0f;
        var moved = false;
        var yawDelta = 0f;
        if (_hasPrevious && deltaTime <= MAX_GAP)
        {
            var delta = position - _previousPosition;
            distance = Vector3.Dot(delta, forward);
            moved = delta.LengthSquared() > MOVE_SPEED_SQR * deltaTime * deltaTime;
            yawDelta = MathF.IEEERemainder(yaw - _previousYaw, MathF.Tau);
        }
        UpdateCurvature(yawDelta, distance, deltaTime);
        _previousPosition = position;
        _previousYaw = yaw;
        _hasPrevious = true;

        var isMoving = moving && moved;
        var active = isMoving || _suspension.IsSimulating;
        if (active)
        {
            _idleTicks = 0;
        }
        else
        {
            if (_idleTicks >= IDLE_TICKS_TO_SLEEP)
            {
                _hasSpringHits = false;
                return;
            }
            _idleTicks++;
        }

        _suspension.InertiaOffset = MathF.Asin(Math.Clamp(-forward.Y, -1f, 1f)) * Mathf.Rad2Deg * inertia;
        _suspension.Simulate(deltaTime, root, _hits, _springCastOrigins, _hasSpringHits);

        var body = _suspension.GetBodyLocalMatrix() * root;
        if (active)
        {
            CastRays(body);
        }
        _hasSpringHits = active;

        Matrix4x4.Invert(body, out var bodyFromWorld);
        var job = new BTRWheelsJob
        {
            Setups = _setups,
            Hits = _hits,
            States = _states,
            BodyFromWorld = bodyFromWorld,
            WheelCount = _wheelCount,
            HitOffset = SPRINGS,
            HasHits = active,
            RotateOn = isMoving,
            DeltaTime = deltaTime,
            Distance = distance,
            Curvature = _curvature,
            Speed = speed,
        };
        for (var i = 0; i < _transforms.Length; i++)
        {
            job.Execute(i, _transforms[i]);
        }
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        _cullingGroup?.Dispose();
        _cullingGroup = null;
        _cullingCamera = null;
    }

    private void CastRays(in Matrix4x4 body)
    {
        var direction = -body.Up.Normalized;
        for (var i = 0; i < SPRINGS; i++)
        {
            var origin = Vector3.Transform(_suspension.GetSpringLocalPosition(i), body);
            _springCastOrigins[i] = origin;
            CastRay(i, origin, direction, _suspension.GetSpringRayLength(i));
        }

        for (var i = 0; i < _wheelCount; i++)
        {
            CastRay(SPRINGS + i, Vector3.Transform(_checkerLocal[i], body), direction, CHECKER_RAY_LENGTH);
        }

        var filter = new BTRGroundHitsFilterJob
        {
            RawHits = _rawHits,
            IgnoredColliders = _ignoredColliders,
            Hits = _hits,
            MaxHits = MAX_HITS_PER_RAY,
        };
        filter.Execute();
    }

    private void CastRay(int index, Vector3 origin, Vector3 direction, float length)
    {
        var count = Physics.RaycastNonAlloc(origin.ToUnity(), direction.ToUnity(), _rayHits, length, _layerMask);
        var target = _rawHits.AsSpan(index * MAX_HITS_PER_RAY, MAX_HITS_PER_RAY);
        _rayHits.AsSpan()[..count].CopyTo(target);
        target[count..].Clear();
    }

    private void UpdateCurvature(float yawDelta, float distance, float deltaTime)
    {
        if (Math.Abs(distance) < MIN_CURVATURE_DISTANCE)
        {
            return;
        }

        var curvature = Math.Clamp(yawDelta / distance, -MAX_CURVATURE, MAX_CURVATURE);
        _curvature += (curvature - _curvature) * Math.Clamp(1f - MathF.Exp(-CURVATURE_SHARPNESS * deltaTime), 0f, 1f);
    }

    private bool ShouldUpdate()
    {
        var camera = CameraManager.Exist ? CameraManager.Instance.Camera : null;
        if (camera == null)
        {
            return true;
        }

        if (_cullingCamera is null || camera.Pointer != _cullingCamera.Pointer)
        {
            BindCamera(camera);
        }

        _spheres[0] = new BoundingSphere(_root.position, CULL_RADIUS);
        if (!_cullingGroup.IsVisible(0))
        {
            _frameCounter = 0;
            return false;
        }

        var interval = _cullingGroup.GetDistance(0) switch
        {
            0 => 1,
            1 => MID_INTERVAL,
            _ => FAR_INTERVAL,
        };
        if (++_frameCounter < interval)
        {
            return false;
        }

        _frameCounter = 0;
        return true;
    }

    private void BindCamera(Camera camera)
    {
        if (_cullingGroup is null)
        {
            _cullingGroup = new CullingGroup();
            _cullingGroup.SetBoundingSpheres(_spheres);
            _cullingGroup.SetBoundingSphereCount(1);
            _cullingGroup.SetBoundingDistances(new Il2CppStructArray<float>([NEAR_DISTANCE, MID_DISTANCE, float.PositiveInfinity]));
        }

        _cullingGroup.targetCamera = camera;
        _cullingGroup.SetDistanceReferencePoint(camera.transform);
        _cullingCamera = camera;
    }
}
