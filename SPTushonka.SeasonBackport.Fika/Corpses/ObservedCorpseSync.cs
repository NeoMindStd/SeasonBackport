using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using EFT;
using EFT.Interactive;
using EFT.Network;
using JsonType;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Fika.Corpses;

internal sealed class ObservedCorpseSync(ObservedCorpse corpse)
{
    private const int BoneCount = 12;
    private const float PacketStarveTimeout = 2f;
    private const double BufferFillTimescale = 0.5;
    private const float MaxTargetSpeed = 12f;
    private const float MaxTargetAngularSpeed = 1080f;
    private const float CorrectionSharpness = 6f;
    private const float CorrectionSpeed = 1f;
    private const float CorrectionAngularSpeed = 180f;
    private const float QuaternionDotEpsilon = 0.999999f;

    private static readonly Dictionary<IntPtr, ObservedCorpseSync> Moving = [];

    private readonly SnapshotInterpolator<ObservedCorpse.CorpseSnapshot> _interpolator = corpse._interpolator;
    private bool _hasTargetPacket;
    private bool _targetPacketIsFinal;
    private bool _targetPacketChanged;
    private CorpseTransformSyncs _targetPacket;
    private bool _hasPrevTarget;
    private CorpseTransformSyncs _prevTargetPacket;
    private bool _hasVisualPacket;
    private bool _visualReachedTargetPacket;
    private CorpseTransformSyncs _visualPacket;

    public static void ApplyNetPacket(ObservedCorpse corpse, CorpseSyncPacket packet, float remoteTime)
    {
        if (corpse._isDone)
        {
            if (!corpse._doneByPacketLoss)
            {
                return;
            }

            corpse.ResumeAfterPacketLoss();
        }

        corpse.EnsureInterpolator();
        corpse.BeginNetworkAuthority();
        corpse._lastPacketTime = Time.time;
        if (!Moving.TryGetValue(corpse.Pointer, out var sync))
        {
            sync = new ObservedCorpseSync(corpse);
            Moving.Add(corpse.Pointer, sync);
        }

        sync.ApplyNetPacket(packet, remoteTime);
    }

    public static bool TryLateUpdate(ObservedCorpse corpse)
    {
        // Taken out first, so a failure happens once and the game's own method ends the movement
        if (!Moving.Remove(corpse.Pointer, out var sync))
        {
            return false;
        }

        if (!corpse._isDone && sync.LateUpdate())
        {
            Moving.Add(corpse.Pointer, sync);
        }

        return true;
    }

    public static void Reset()
    {
        Moving.Clear();
    }

    private void ApplyNetPacket(CorpseSyncPacket packet, float remoteTime)
    {
        if (_targetPacketIsFinal)
        {
            return;
        }

        if (packet.Done && corpse._forceTransformSyncOnDone)
        {
            SetTarget(packet.TransformSyncs, true, false);
            return;
        }

        var isFirst = _interpolator.snapshots._size == 0;
        if (!isFirst && _interpolator._localTimeline > remoteTime)
        {
            if (packet.Done)
            {
                SetTarget(packet.TransformSyncs, true, false);
            }

            return;
        }

        _interpolator.Add(
            new ObservedCorpse.CorpseSnapshot
            {
                _remoteTime_k__BackingField = remoteTime,
                _localTime_k__BackingField = Time.time,
                TransformSyncs = packet.TransformSyncs,
                Done = packet.Done,
            }
        );
        if (isFirst)
        {
            _interpolator._localTimeline = Math.Max(_interpolator._localTimeline, remoteTime);
            SetTarget(packet.TransformSyncs, packet.Done, false);
        }
    }

    private bool LateUpdate()
    {
        corpse.AttachWeaponToPalm();
        var deltaTime = Time.deltaTime;
        if (!_targetPacketIsFinal)
        {
            UpdateInterpolation(deltaTime);
        }

        if (_hasTargetPacket && (_targetPacketChanged || !_visualReachedTargetPacket))
        {
            FollowTarget(deltaTime);
        }

        if (_targetPacketIsFinal)
        {
            if (!_visualReachedTargetPacket)
            {
                return true;
            }
        }
        else if (Time.time - corpse._lastPacketTime < PacketStarveTimeout)
        {
            return true;
        }
        else
        {
            corpse._doneByPacketLoss = true;
        }

        corpse.CompleteNetworkSync();
        return false;
    }

    private void UpdateInterpolation(float deltaTime)
    {
        if (!corpse._bufferReady)
        {
            if (corpse.IsBufferReady())
            {
                corpse._bufferReady = true;
                _interpolator._localTimescale = 1.0;
            }
            else if (_interpolator.snapshots._size >= 2)
            {
                _interpolator._localTimescale = BufferFillTimescale;
            }
        }

        if (_interpolator.TryInterpolate(deltaTime, ObservedCorpse.InterpolateSnapshot, out var snapshot))
        {
            SetTarget(snapshot.TransformSyncs, snapshot.Done, true);
        }
    }

    private void SetTarget(CorpseTransformSyncs target, bool isFinal, bool isInterpolated)
    {
        if (!isInterpolated)
        {
            _hasPrevTarget = false;
        }

        _targetPacket = target;
        _hasTargetPacket = true;
        _targetPacketChanged = true;
        _visualReachedTargetPacket = false;
        if (isFinal)
        {
            _targetPacketIsFinal = true;
        }
    }

    // The interop takes the address of a struct without pinning it, so it only gets structs on the stack
    private void FollowTarget(float deltaTime)
    {
        var target = _targetPacket;
        var visual = _visualPacket;
        if (!_hasVisualPacket)
        {
            corpse.CaptureWorldTransformSyncs(ref visual);
            _hasVisualPacket = true;
        }

        MeasureOffsets(ref visual, ref target, out var offset, out var angle);
        var targetOffset = 0f;
        var targetAngle = 0f;
        if (_hasPrevTarget)
        {
            MeasureOffsets(ref _prevTargetPacket, ref target, out targetOffset, out targetAngle);
        }

        _prevTargetPacket = target;
        _hasPrevTarget = true;
        _targetPacketChanged = false;

        var correction = 1f - MathF.Exp(-CorrectionSharpness * deltaTime);
        var maxOffset = MathF.Min(targetOffset, MaxTargetSpeed * deltaTime) + correction * offset + CorrectionSpeed * deltaTime;
        var maxAngle = MathF.Min(targetAngle, MaxTargetAngularSpeed * deltaTime) + correction * angle + CorrectionAngularSpeed * deltaTime;
        var progress = 1f;
        if (offset > maxOffset)
        {
            progress = MathF.Min(progress, maxOffset / offset);
        }

        if (angle > maxAngle)
        {
            progress = MathF.Min(progress, maxAngle / angle);
        }

        _visualReachedTargetPacket = progress >= 1f;
        visual = _visualReachedTargetPacket ? target : CorpseTransformSyncs.Interpolate(ref visual, ref target, progress);
        corpse.ApplyWorldTransformSyncs(ref visual);
        _visualPacket = visual;
    }

    private static void MeasureOffsets(ref CorpseTransformSyncs from, ref CorpseTransformSyncs to, out float offset, out float angle)
    {
        ref var firstFrom = ref Unsafe.As<CorpseTransformSyncs, TransformSync>(ref from);
        ref var firstTo = ref Unsafe.As<CorpseTransformSyncs, TransformSync>(ref to);
        var maxSqrOffset = 0f;
        var minDot = 1f;
        for (var i = 0; i < BoneCount; i++)
        {
            ref var a = ref Unsafe.Add(ref firstFrom, i);
            ref var b = ref Unsafe.Add(ref firstTo, i);
            var x = b.Position.x - a.Position.x;
            var y = b.Position.y - a.Position.y;
            var z = b.Position.z - a.Position.z;
            maxSqrOffset = MathF.Max(maxSqrOffset, x * x + y * y + z * z);
            var dot = a.Rotation.x * b.Rotation.x + a.Rotation.y * b.Rotation.y + a.Rotation.z * b.Rotation.z + a.Rotation.w * b.Rotation.w;
            minDot = MathF.Min(minDot, MathF.Abs(dot));
        }

        offset = MathF.Sqrt(maxSqrOffset);
        angle = DotToAngle(minDot);
    }

    private static float DotToAngle(float dot)
    {
        return dot >= QuaternionDotEpsilon ? 0f : 2f * MathF.Acos(dot) * Mathf.Rad2Deg;
    }
}
