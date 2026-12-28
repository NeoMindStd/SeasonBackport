using System;
using UnityEngine;

namespace EFT;

public sealed class GpsBtrVehiclePointData(Player player, Transform btrTransform, Action<IGpsPointData> selectAction)
    : PlayerGpsPointData(player, selectAction)
{
    public override string Id => "btr";

    public override string Name => "UI/Gps/BtrPointName";

    public override string Description => "UI/Gps/BtrPointDescription";

    public override Vector3 DistanceVector => GetVectorFrom(btrTransform.position);
}
