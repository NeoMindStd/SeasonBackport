using System;
using UnityEngine;

namespace EFT;

public abstract class PlayerGpsPointData(Player player, Action<IGpsPointData> selectAction) : IGpsPointData
{
    public abstract string Id { get; }

    public abstract string Name { get; }

    public abstract string Description { get; }

    public abstract Vector3 DistanceVector { get; }

    public virtual bool IsDefaultExit => false;

    public virtual bool IsNear => DistanceVector.sqrMagnitude < PlayerGpsController.NearSqrDist;

    protected Player Player { get; } = player;

    public void SelectAction()
    {
        selectAction(this);
    }

    protected Vector3 GetVectorFrom(Vector3 point)
    {
        var vector = Player.Position - point;
        vector.y = 0f;
        return vector;
    }
}
