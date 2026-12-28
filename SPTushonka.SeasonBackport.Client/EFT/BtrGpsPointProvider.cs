using System;
using System.Collections.Generic;
using EFT.Vehicle;
using SPTushonka.SeasonBackport.Gps;

namespace EFT;

public sealed class BtrGpsPointProvider(PlayerGpsController controller) : PlayerGpsPointProvider(controller)
{
    public override EGpsPointCategory Category => EGpsPointCategory.Btr;

    public override List<IGpsPointData> GetPoints()
    {
        List<IGpsPointData> points = [];
        var map = BtrController.Instance?.MapPathsConfiguration;
        if (map == null)
        {
            return points;
        }

        foreach (var stop in GetActiveStops(map))
        {
            var destination = map.PathDestinations.Find((Func<PathDestination, bool>)(place => place.id == stop));
            if (destination == null)
            {
                continue;
            }

            points.Add(
                new GpsBtrDestinationPointData(
                    Controller.Player,
                    destination.transform.position,
                    $"BtrPoint{points.Count + 1}",
                    $"Trading/Dialog/PlayerTaxi/{GpsRaid.Location.Id}/{stop}/Name".Localized(),
                    Controller.SelectPoint
                )
            );
        }

        return points;
    }

    private static List<string> GetActiveStops(MapPathConfig map)
    {
        List<string> stops = [];
        foreach (var path in map.PathsConfiguration.pathsConfigurations)
        {
            if (!path.active)
            {
                continue;
            }

            foreach (var stop in path.pathPoints)
            {
                if (!stops.Contains(stop))
                {
                    stops.Add(stop);
                }
            }
        }

        return stops;
    }
}
