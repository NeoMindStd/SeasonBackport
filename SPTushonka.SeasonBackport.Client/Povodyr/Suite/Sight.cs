using System.Collections.Generic;
using Comfort.Common;
using EFT;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Povodyr.Suite;

internal static class Sight
{
    public static List<Vector3> GetEnemyPositions()
    {
        List<Vector3> positions = [];
        foreach (var player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
        {
            if (AIPlaceInfoPovadyrPhantom.IsPovadyrEnemy(player))
            {
                positions.Add(player.Position);
            }
        }

        return positions;
    }

    public static float GetDistance(Vector3 position, List<Vector3> others)
    {
        var closest = float.MaxValue;
        foreach (var other in others)
        {
            closest = Mathf.Min(closest, Vector3.Distance(position, other));
        }

        return closest;
    }

    public static bool IsBlocked(Vector3 from, Vector3 to)
    {
        return Physics.Linecast(from + BotOwner.STAY_HEIGHT, to + BotOwner.STAY_HEIGHT, LayersMaskController.HighPolyWithTerrainMask);
    }
}
