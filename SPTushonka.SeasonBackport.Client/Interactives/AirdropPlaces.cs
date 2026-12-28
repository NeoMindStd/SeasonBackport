using System.Collections.Generic;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Interactives;

internal static class AirdropPlaces
{
    private static readonly Dictionary<string, Dictionary<string, float[]>> _placesByScene = InteractivesData.Load<
        Dictionary<string, float[]>
    >("AirdropPoints");

    public static void Move(LocationScene location, string scene)
    {
        if (!_placesByScene.TryGetValue(scene, out var places))
        {
            return;
        }

        foreach (var point in location.AirdropPoints)
        {
            if (places.TryGetValue(point.name, out var place))
            {
                point.transform.localPosition = new Vector3(place[0], place[1], place[2]);
            }
        }
    }
}
