using System.Collections.Generic;
using UnityEngine;

namespace EFT.Vehicle.Vehicles;

/// <summary>
///     Keeps the nearest hit of each ray that is not part of the BTR
/// </summary>
public struct BTRGroundHitsFilterJob
{
    public RaycastHit[] RawHits;
    public HashSet<ulong> IgnoredColliders;
    public RaycastHit[] Hits;
    public int MaxHits;

    public readonly void Execute()
    {
        for (var ray = 0; ray < Hits.Length; ray++)
        {
            var nearest = -1;
            var nearestDistance = float.MaxValue;
            for (var i = ray * MaxHits; i < (ray + 1) * MaxHits; i++)
            {
                ref readonly var hit = ref RawHits[i];
                var collider = hit.m_Collider.m_rawData;
                if (collider != 0 && hit.m_Distance < nearestDistance && !IsIgnored(collider))
                {
                    nearest = i;
                    nearestDistance = hit.m_Distance;
                }
            }

            Hits[ray] = nearest < 0 ? default : RawHits[nearest];
        }
    }

    private readonly bool IsIgnored(ulong collider)
    {
        return IgnoredColliders.Contains(collider);
    }
}
