using System;
using System.Collections.Generic;
using EFT;
using SPTushonka.SeasonBackport.Povodyr.Suite;
using UnityEngine;
using Random = UnityEngine.Random;

internal sealed class BossPovadyrEntryPoints(BotOwner bot)
{
    private const int ENDS_COUNT = 6;
    private const int DISCARD_CLOSEST_TO_ENEMIES = 3;
    private const float MIN_ENDS_SEPARATION = 5f;

    private readonly Dictionary<AIPlaceInfoPovadyrPhantom, List<Vector3>> _ends = [];

    public bool TryPick(AIPlaceInfoPovadyrPhantom area, out Vector3 position)
    {
        if (!_ends.TryGetValue(area, out var ends))
        {
            ends = PickEnds(area);
            _ends[area] = ends;
        }

        position = default;
        if (ends.Count == 0)
        {
            return false;
        }

        List<Vector3> sorted = [.. ends];
        var enemies = Sight.GetEnemyPositions();
        var skipped = 0;
        if (enemies.Count > 0)
        {
            sorted.Sort((left, right) => Sight.GetDistance(left, enemies).CompareTo(Sight.GetDistance(right, enemies)));
            skipped = Math.Min(DISCARD_CLOSEST_TO_ENEMIES, sorted.Count - 1);
        }

        position = sorted[Random.Range(skipped, sorted.Count)];
        return true;
    }

    private List<Vector3> PickEnds(AIPlaceInfoPovadyrPhantom area)
    {
        List<Vector3> ends = [];
        List<Vector3> known = [area.Center];
        var candidates = CollectCandidates(area);
        while (ends.Count < Math.Min(ENDS_COUNT, candidates.Count))
        {
            var farthest = Vector3.zero;
            var farthestDistance = -1f;
            foreach (var candidate in candidates)
            {
                var distance = Dist2D(candidate, known);
                if (distance > farthestDistance)
                {
                    farthestDistance = distance;
                    farthest = candidate;
                }
            }

            if (ends.Count > 0 && farthestDistance < MIN_ENDS_SEPARATION)
            {
                break;
            }

            ends.Add(farthest);
            known = ends;
        }

        return ends;
    }

    private List<Vector3> CollectCandidates(AIPlaceInfoPovadyrPhantom area)
    {
        List<Vector3> candidates = [];
        foreach (var point in bot.BotsController.CoversData.Points)
        {
            if (point.ConnectionGroup == area.ConnectionGroup && area.Contains(point.Position))
            {
                candidates.Add(point.Position);
            }
        }

        candidates.AddRange(area.TeleportPoints);
        return candidates;
    }

    private static float Dist2D(Vector3 point, List<Vector3> others)
    {
        var closest = float.MaxValue;
        foreach (var other in others)
        {
            var offset = point - other;
            offset.y = 0f;
            closest = Mathf.Min(closest, offset.magnitude);
        }

        return closest;
    }
}
