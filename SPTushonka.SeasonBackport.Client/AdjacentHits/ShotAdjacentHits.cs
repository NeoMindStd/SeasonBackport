using System;
using System.Collections.Generic;
using EFT.Ballistics;
using UnityEngine;

namespace SPTushonka.SeasonBackport.AdjacentHits;

// The game's own check starts behind the surface of a body part that touches the one the bullet leaves
internal static class ShotAdjacentHits
{
    private const float RayOffset = 0.0025f;
    private const float RayLength = 0.005f;
    private const float HitOffset = 0.002f;
    private const float MinSqrDistance = 0.000004f;

    private static readonly Dictionary<IntPtr, RaycastHit> _hits = [];

    public static bool TryFind(Shot shot, Vector3 direction, out RaycastHit hit)
    {
        hit = default;
        var bodyPart = shot.HittedBallisticCollider?.TryCast<BodyPartCollider>();
        if (bodyPart == null)
        {
            return false;
        }

        var player = bodyPart.Player?.Pointer;
        var position = shot.HitPoint;
        var hits = Shot._hits;
        var count = Physics.RaycastNonAlloc(
            position - direction * RayOffset,
            direction,
            hits,
            RayLength,
            BallisticsCalculatorConstants.SpiritHitMaskSecondPass
        );
        var found = false;
        for (var i = 0; i < count; i++)
        {
            var candidate = hits[i];
            if (found && hit.distance <= candidate.distance)
            {
                continue;
            }

            if (!Shot.TryGetBallisticCollider(candidate, out var collider))
            {
                continue;
            }

            var part = collider?.TryCast<BodyPartCollider>();
            if (part == null || part.Player?.Pointer != player || IsAlreadyHit(shot, part))
            {
                continue;
            }

            hit = candidate;
            found = true;
        }

        if (found)
        {
            hit.point = position + direction * HitOffset;
        }

        return found;
    }

    public static void Set(Shot shot, RaycastHit? hit)
    {
        if (hit != null)
        {
            _hits[shot.Pointer] = hit.Value;
        }
        else if (_hits.Count > 0)
        {
            // Shots come from a pool
            _hits.Remove(shot.Pointer);
        }
    }

    public static bool TryApply(Shot shot)
    {
        if (_hits.Count == 0 || !_hits.TryGetValue(shot.Pointer, out var hit) || hit.collider == null)
        {
            return false;
        }

        if ((shot._currentPosition - shot.StartPosition).sqrMagnitude < MinSqrDistance)
        {
            return false;
        }

        _hits.Remove(shot.Pointer);
        shot._hit = hit;
        shot.IsForwardHit = true;
        return true;
    }

    private static bool IsAlreadyHit(Shot shot, BodyPartCollider part)
    {
        for (var current = shot; current != null; current = current.Parent)
        {
            if (current.HittedBallisticCollider == part)
            {
                return true;
            }
        }

        return false;
    }
}
