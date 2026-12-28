using System;
using UnityEngine;

namespace EFT;

public sealed class GpsBtrDestinationPointData(
    Player player,
    Vector3 pointPosition,
    string id,
    string name,
    Action<IGpsPointData> selectAction
) : PlayerGpsPointData(player, selectAction)
{
    public override string Id { get; } = id;

    public override string Name { get; } = name;

    public override string Description => null;

    public override Vector3 DistanceVector => GetVectorFrom(pointPosition);
}
