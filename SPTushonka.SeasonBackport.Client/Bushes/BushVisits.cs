using System.Collections.Generic;
using EFT.Interactive;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Bushes;

/// <summary>
///     Number of colliders of a bush that a player touches. Most bushes have more than one
/// </summary>
internal static class BushVisits
{
    private static readonly Dictionary<BushVisit, int> Counts = [];

    public static void Add(TreeInteractive bush, Collider player)
    {
        var visit = new BushVisit(bush.Pointer, player.Pointer);
        Counts[visit] = Counts.GetValueOrDefault(visit) + 1;
    }

    public static bool RemoveLast(TreeInteractive bush, Collider player)
    {
        var visit = new BushVisit(bush.Pointer, player.Pointer);
        var count = Counts.GetValueOrDefault(visit) - 1;
        if (count > 0)
        {
            Counts[visit] = count;
            return false;
        }

        Counts.Remove(visit);
        return true;
    }

    public static void Clear()
    {
        Counts.Clear();
    }
}
