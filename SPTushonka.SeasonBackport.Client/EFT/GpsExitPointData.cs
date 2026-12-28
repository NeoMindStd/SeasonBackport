using System;
using EFT.Interactive;
using SPTushonka.SeasonBackport.Gps;
using UnityEngine;

namespace EFT;

public sealed class GpsExitPointData(ExfiltrationPoint exit, Player player, int number, Action<IGpsPointData> selectAction)
    : PlayerGpsPointData(player, selectAction)
{
    private const float DistanceInsideCollider = 1f;

    private readonly Collider _collider = exit.ExtendedCollider != null ? exit.ExtendedCollider : exit.GetComponent<Collider>();
    private readonly Vector3 _center = exit.transform.position;

    public override string Id { get; } = exit.Id.ToString();

    public override string Name { get; } = $"{"EXFIL".Localized()}{number:00}";

    public override string Description { get; } = exit.Settings.Name;

    public override bool IsDefaultExit { get; } = GpsData.IsDefaultExit(GpsRaid.Location, exit.Settings.Name);

    public override bool IsNear => IsInside || (!IsColliderActive && base.IsNear);

    public override Vector3 DistanceVector
    {
        get
        {
            if (!IsColliderActive)
            {
                return GetVectorFrom(_center);
            }

            if (IsInside)
            {
                return Vector3.zero;
            }

            var edge = _collider.ClosestPoint(Player.Position);
            return GetVectorFrom(Vector3.MoveTowards(edge, _center, DistanceInsideCollider));
        }
    }

    private bool IsColliderActive => _collider != null && _collider.enabled && _collider.gameObject.activeInHierarchy;

    private bool IsInside => exit != null && exit.Entered.Contains(Player);
}
