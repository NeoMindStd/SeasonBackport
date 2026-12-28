using System;
using SPTushonka.SeasonBackport.Gps;
using UnityEngine;

namespace EFT;

public sealed class GpsQuestPointData(Player player, GpsQuestPointInfo gpsInfo, Action<IGpsPointData> selectAction)
    : PlayerGpsPointData(player, selectAction)
{
    public override string Id => gpsInfo.Id;

    public override string Name => gpsInfo.Name;

    public override string Description => gpsInfo.Description;

    public override Vector3 DistanceVector => GetVectorFrom(new Vector3(gpsInfo.Coordinates.X, 0f, gpsInfo.Coordinates.Z));
}
