using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;
using Vector2 = System.Numerics.Vector2;

internal sealed class DoorSwingArea
{
    private const float SAME_FLOOR_DELTA_Y = 0.6f;
    private const float MIN_LENGTH = 0.0001f;
    private const float FLOOR_OFFSET_Y = 1f;
    private const float CANDIDATE_CLEARANCE = 0.55f;
    private const float CANDIDATE_CLEARANCE_FAR = 0.95f;
    private const int CANDIDATE_RING_STEPS = 7;
    private const float CANDIDATE_SAMPLE_DIST = 0.6f;
    private const float CANDIDATE_MAX_XZ_SNAP = 0.15f;
    private const float CANDIDATE_MAX_Y_SNAP = 0.5f;
    private const float CENTER_MAX_XZ_SNAP = 0.3f;
    private const float BOT_SAMPLE_DIST = 0.5f;
    private const float MAX_PUSH_DIST = 1.5f;
    private const int MAX_RAYCAST_CHECKS = 3;

    private readonly Vector2 _hinge;
    private readonly Vector2 _dirClosed;
    private readonly Vector2 _dirOpen;
    private readonly float _closedLength;
    private readonly float _radius;
    private readonly float _sign;
    private readonly float _centerY;
    private readonly List<int> _sortedCandidates = [];
    private readonly List<float> _sortedDistances = [];
    private List<Vector3> _escapeCandidates;

    public DoorSwingArea(Vector3 hinge, Vector3 closedEnd, Vector3 openEnd, Vector3 breachEnd)
    {
        _hinge = ToXZ(hinge);
        _centerY = hinge.y;

        var closed = ToXZ(closedEnd) - _hinge;
        var open = ToXZ(openEnd) - _hinge;
        var breach = ToXZ(breachEnd) - _hinge;
        var closedLength = closed.Length();
        var openLength = open.Length();
        var breachLength = breach.Length();
        if (closedLength < MIN_LENGTH || openLength < MIN_LENGTH)
        {
            return;
        }

        _dirClosed = closed / closedLength;
        _dirOpen = open / openLength;
        _closedLength = closedLength;
        _radius = Math.Max(closedLength, openLength);
        if (breachLength > MIN_LENGTH)
        {
            var breachDir = breach / breachLength;
            if (Vector2.Dot(_dirOpen, _dirClosed) > Vector2.Dot(breachDir, _dirClosed))
            {
                _dirOpen = breachDir;
            }

            _radius = Math.Max(_radius, breachLength);
        }

        var cross = Cross(_dirClosed, _dirOpen);
        if (Math.Abs(cross) < MIN_LENGTH)
        {
            return;
        }

        _sign = cross < 0f ? -1f : 1f;
        Valid = true;
    }

    public bool Valid { get; }

    public bool IsInside(Vector3 position, float radius)
    {
        if (!Valid || !IsSameFloor(position))
        {
            return false;
        }

        var point = ToXZ(position) - _hinge;
        var reach = radius + _radius;
        if (point.LengthSquared() > reach * reach)
        {
            return false;
        }

        if (Cross(_dirClosed, point) * _sign >= 0f && Cross(point, _dirOpen) * _sign >= 0f)
        {
            return true;
        }

        if (radius <= 0f)
        {
            return false;
        }

        var sqrRadius = radius * radius;
        return sqrRadius >= DistToEdgeSqr(point, _dirClosed, _radius) || sqrRadius >= DistToEdgeSqr(point, _dirOpen, _radius);
    }

    public void PrecalcEscapePoints()
    {
        if (_escapeCandidates != null)
        {
            return;
        }

        _escapeCandidates = [];
        if (!Valid)
        {
            return;
        }

        var angle = (float)Math.Acos(Math.Clamp(Vector2.Dot(_dirClosed, _dirOpen), -1f, 1f)) * _sign;
        var y = _centerY - FLOOR_OFFSET_Y;
        var hasCenter = TrySampleCenter(Rotate(_dirClosed, angle * 0.5f), y, out var center);

        for (var i = 0; i < CANDIDATE_RING_STEPS; i++)
        {
            var dir = Rotate(_dirClosed, (i + 0.5f) / CANDIDATE_RING_STEPS * angle);
            TryAddCandidate(_hinge + dir * (_radius + CANDIDATE_CLEARANCE), y, hasCenter, center);
            TryAddCandidate(_hinge + dir * (_radius + CANDIDATE_CLEARANCE_FAR), y, hasCenter, center);
        }

        var behindLeaf = new Vector2(-_dirOpen.Y, _dirOpen.X) * _sign * CANDIDATE_CLEARANCE;
        for (var i = 1; i <= 3; i++)
        {
            TryAddCandidate(_hinge + _dirOpen * (i * _radius / 3f) + behindLeaf, y, hasCenter, center);
        }
    }

    public EDoorEscapeResult GetEscapePoint(Vector3 position, float radius, Vector3 currentEnd, Vector3 targetEnd, out Vector3 escapePoint)
    {
        escapePoint = position;
        if (!Valid || !IsSameFloor(position))
        {
            return EDoorEscapeResult.NotNeeded;
        }

        var current = ToXZ(currentEnd) - _hinge;
        var target = ToXZ(targetEnd) - _hinge;
        var currentLength = current.Length();
        var targetLength = target.Length();
        if (currentLength < MIN_LENGTH || targetLength < MIN_LENGTH)
        {
            return EDoorEscapeResult.NotNeeded;
        }

        var currentDir = current / currentLength;
        var targetDir = target / targetLength;
        if (Vector2.Dot(currentDir, targetDir) > 0.9999f)
        {
            return EDoorEscapeResult.NotNeeded;
        }

        var motionSign = Vector2.Dot(_dirClosed, targetDir) > Vector2.Dot(_dirClosed, currentDir) ? -_sign : _sign;
        var bot = ToXZ(position) - _hinge;
        if (!IsInSweep(bot, radius, currentDir, targetDir, targetLength, motionSign))
        {
            return EDoorEscapeResult.NotNeeded;
        }

        var filter = new CandidateFilter
        {
            Sweep = true,
            Radius = radius,
            CurrentDir = currentDir,
            TargetDir = targetDir,
            TargetLength = targetLength,
            MotionSign = motionSign,
        };
        return SelectCandidate(position, bot, currentDir, currentLength, filter, out escapePoint);
    }

    public EDoorEscapeResult GetLeafOverlapEscape(Vector3 position, float radius, Vector3 leafEnd, out Vector3 escapePoint)
    {
        escapePoint = position;
        if (!Valid || !IsSameFloor(position))
        {
            return EDoorEscapeResult.NotNeeded;
        }

        var leaf = ToXZ(leafEnd) - _hinge;
        var leafLength = leaf.Length();
        if (leafLength < MIN_LENGTH)
        {
            return EDoorEscapeResult.NotNeeded;
        }

        var leafDir = leaf / leafLength;
        var bot = ToXZ(position) - _hinge;
        if (DistToEdgeSqr(bot, leafDir, leafLength) > radius * radius)
        {
            return EDoorEscapeResult.NotNeeded;
        }

        var filter = new CandidateFilter
        {
            Radius = radius,
            CurrentDir = leafDir,
            TargetLength = leafLength,
            MotionSign = Cross(leafDir, bot) < 0f ? -1f : 1f,
        };
        return SelectCandidate(position, bot, leafDir, leafLength, filter, out escapePoint);
    }

    private EDoorEscapeResult SelectCandidate(
        Vector3 position,
        Vector2 bot,
        Vector2 currentDir,
        float currentLength,
        in CandidateFilter filter,
        out Vector3 escapePoint
    )
    {
        escapePoint = position;
        PrecalcEscapePoints();
        _sortedCandidates.Clear();
        _sortedDistances.Clear();

        var closedEnd = _dirClosed * _closedLength;
        var currentEnd = currentDir * currentLength;
        for (var i = 0; i < _escapeCandidates.Count; i++)
        {
            var candidate = ToXZ(_escapeCandidates[i]) - _hinge;
            var distance = Vector2.DistanceSquared(candidate, bot);
            if (
                distance > MAX_PUSH_DIST * MAX_PUSH_DIST
                || !IsCandidateAllowed(candidate, filter)
                || SegmentsIntersect(bot, candidate, Vector2.Zero, currentEnd)
                || SegmentsIntersect(bot, candidate, Vector2.Zero, closedEnd)
            )
            {
                continue;
            }

            var index = 0;
            while (index < _sortedDistances.Count && distance > _sortedDistances[index])
            {
                index++;
            }

            _sortedCandidates.Insert(index, i);
            _sortedDistances.Insert(index, distance);
        }

        if (_sortedCandidates.Count == 0)
        {
            return EDoorEscapeResult.NoEscape;
        }

        if (!NavMesh.SamplePosition(position, out var botHit, BOT_SAMPLE_DIST, NavMesh.AllAreas))
        {
            escapePoint = _escapeCandidates[_sortedCandidates[0]];
            return EDoorEscapeResult.Escape;
        }

        var checks = Math.Min(_sortedCandidates.Count, MAX_RAYCAST_CHECKS);
        for (var i = 0; i < checks; i++)
        {
            var candidate = _escapeCandidates[_sortedCandidates[i]];
            if (!NavMesh.Raycast(botHit.position, candidate, out _, NavMesh.AllAreas))
            {
                escapePoint = candidate;
                return EDoorEscapeResult.Escape;
            }
        }

        return EDoorEscapeResult.NoEscape;
    }

    private bool IsCandidateAllowed(Vector2 candidate, in CandidateFilter filter)
    {
        if (filter.Sweep)
        {
            return !IsInSweep(candidate, filter.Radius, filter.CurrentDir, filter.TargetDir, filter.TargetLength, filter.MotionSign);
        }

        return Cross(filter.CurrentDir, candidate) * filter.MotionSign > 0f
            && DistToEdgeSqr(candidate, filter.CurrentDir, filter.TargetLength) > filter.Radius * filter.Radius;
    }

    private bool IsInSweep(Vector2 point, float radius, Vector2 currentDir, Vector2 targetDir, float targetLength, float motionSign)
    {
        var reach = radius + _radius;
        if (point.LengthSquared() > reach * reach)
        {
            return false;
        }

        if (Cross(currentDir, point) * motionSign >= 0f && Cross(point, targetDir) * motionSign >= 0f)
        {
            return true;
        }

        return radius * radius >= DistToEdgeSqr(point, targetDir, targetLength);
    }

    private bool TrySampleCenter(Vector2 middleDir, float y, out Vector3 center)
    {
        for (var i = 1; i <= 3; i++)
        {
            var point = _hinge + middleDir * (_radius * 0.25f * i);
            if (
                NavMesh.SamplePosition(new Vector3(point.X, y, point.Y), out var hit, CANDIDATE_SAMPLE_DIST, NavMesh.AllAreas)
                && Vector2.DistanceSquared(ToXZ(hit.position), point) <= CENTER_MAX_XZ_SNAP * CENTER_MAX_XZ_SNAP
            )
            {
                center = hit.position;
                return true;
            }
        }

        center = default;
        return false;
    }

    private void TryAddCandidate(Vector2 point, float y, bool hasCenter, Vector3 center)
    {
        if (!NavMesh.SamplePosition(new Vector3(point.X, y, point.Y), out var hit, CANDIDATE_SAMPLE_DIST, NavMesh.AllAreas))
        {
            return;
        }

        var position = hit.position;
        if (
            Vector2.DistanceSquared(ToXZ(position), point) > CANDIDATE_MAX_XZ_SNAP * CANDIDATE_MAX_XZ_SNAP
            || Math.Abs(position.y - y) > CANDIDATE_MAX_Y_SNAP
            || hasCenter && NavMesh.Raycast(center, position, out _, NavMesh.AllAreas)
        )
        {
            return;
        }

        _escapeCandidates.Add(position);
    }

    private bool IsSameFloor(Vector3 position)
    {
        return Math.Abs(position.y + FLOOR_OFFSET_Y - _centerY) < SAME_FLOOR_DELTA_Y;
    }

    private static float DistToEdgeSqr(Vector2 point, Vector2 dir, float length)
    {
        var along = Vector2.Dot(dir, point);
        along = along >= 0f ? Math.Min(length, along) : 0f;
        return Vector2.DistanceSquared(point, dir * along);
    }

    private static bool SegmentsIntersect(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        return Cross(b - a, d - a) * Cross(b - a, c - a) < 0f && Cross(d - c, b - c) * Cross(d - c, a - c) < 0f;
    }

    private static Vector2 Rotate(Vector2 vector, float radians)
    {
        var cos = MathF.Cos(radians);
        var sin = MathF.Sin(radians);
        return new Vector2(cos * vector.X - sin * vector.Y, sin * vector.X + cos * vector.Y);
    }

    private static Vector2 ToXZ(Vector3 position)
    {
        return new Vector2(position.x, position.z);
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }

    private struct CandidateFilter
    {
        public bool Sweep;
        public float Radius;
        public Vector2 CurrentDir;
        public Vector2 TargetDir;
        public float TargetLength;
        public float MotionSign;
    }
}
