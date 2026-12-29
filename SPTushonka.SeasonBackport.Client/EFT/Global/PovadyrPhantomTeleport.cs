using System.Collections.Generic;
using EFT;
using SPTushonka.SeasonBackport.Povodyr.Suite;
using UnityEngine;

internal static class PovadyrPhantomTeleport
{
    public static bool TryPick(BotOwner bot, PovadyrStage stage, BossPovadyrReleaseSettings settings, out Vector3 position)
    {
        var points = KeepSameCgPoints(bot, stage.Area);
        position = default;
        if (points.Count == 0)
        {
            return false;
        }

        position = PickPosition(points, stage.CopyEnemyPositions(), settings);
        return true;
    }

    private static Vector3 PickPosition(List<Vector3> points, List<Vector3> enemies, BossPovadyrReleaseSettings settings)
    {
        if (enemies.Count == 0)
        {
            return GetRandom(points);
        }

        List<Vector3> hidden = [];
        List<Vector3> inRange = [];
        foreach (var point in points)
        {
            if (!IsHidden(point, enemies))
            {
                continue;
            }

            hidden.Add(point);
            var distance = Sight.GetDistance(point, enemies);
            if (distance >= settings.TeleportMinEnemyDist && distance <= settings.TeleportMaxEnemyDist)
            {
                inRange.Add(point);
            }
        }

        if (inRange.Count > 0)
        {
            return GetRandom(inRange);
        }

        return hidden.Count > 0 ? GetRandom(hidden) : PickFarthestRandomDirection(points, enemies);
    }

    private static bool IsHidden(Vector3 point, List<Vector3> enemies)
    {
        foreach (var enemy in enemies)
        {
            if (!Sight.IsBlocked(point, enemy))
            {
                return false;
            }
        }

        return true;
    }

    private static Vector3 GetRandom(List<Vector3> points)
    {
        return points[Random.Range(0, points.Count)];
    }

    private static Vector3 PickFarthestRandomDirection(List<Vector3> points, List<Vector3> enemies)
    {
        var center = Vector3.zero;
        foreach (var enemy in enemies)
        {
            center += enemy / enemies.Count;
        }

        var direction = Random.insideUnitSphere;
        direction.y = 0f;
        var farthest = points[0];
        var farthestDistance = float.MinValue;
        foreach (var point in points)
        {
            var distance = Vector3.Dot(point - center, direction);
            if (distance > farthestDistance)
            {
                farthestDistance = distance;
                farthest = point;
            }
        }

        return farthest;
    }

    private static List<Vector3> KeepSameCgPoints(BotOwner bot, AIPlaceInfoPovadyrPhantom area)
    {
        List<Vector3> all = [.. area.TeleportPoints];
        if (bot.StartCorePoint == null)
        {
            return all;
        }

        var group = bot.StartCorePoint.ConnectionGroupId;
        List<Vector3> same = [];
        for (var i = 0; i < all.Count; i++)
        {
            if (area.GetTeleportPointCg(i) == group)
            {
                same.Add(all[i]);
            }
        }

        return same.Count > 0 ? same : all;
    }
}
