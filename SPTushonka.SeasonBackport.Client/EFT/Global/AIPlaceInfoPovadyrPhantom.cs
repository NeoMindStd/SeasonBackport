using System.Collections.Generic;
using EFT;
using SPTushonka.SeasonBackport.Povodyr;
using UnityEngine;

internal sealed class AIPlaceInfoPovadyrPhantom
{
    private const float CONTAINS_EPSILON_SQR = 0.0001f;

    private readonly Bounds _area;
    private readonly List<Vector3> _teleportPoints = [];
    private readonly List<int> _teleportPointCgs = [];

    public AIPlaceInfoPovadyrPhantom(SceneStage data)
    {
        ConnectionGroup = data.ConnectionGroup;
        _area = new Bounds(SceneObjects.ToVector(data.Center), SceneObjects.ToVector(data.Size));
        for (var i = 0; i < data.TeleportPoints.Length; i++)
        {
            var point = SceneObjects.ToVector(data.TeleportPoints[i]);
            if (Contains(point))
            {
                _teleportPoints.Add(point);
                _teleportPointCgs.Add(data.TeleportPointGroups[i]);
            }
        }
    }

    public int ConnectionGroup { get; }

    public Vector3 Center
    {
        get { return _area.center; }
    }

    public IReadOnlyList<Vector3> TeleportPoints
    {
        get { return _teleportPoints; }
    }

    public static bool IsPovadyrEnemy(Player player)
    {
        return player != null
            && player.HealthController.IsAlive
            && !(player.IsAI && PovodyrRoles.Contains(player.Profile.Info.Settings.Role));
    }

    public bool Contains(Vector3 position)
    {
        return _area.SqrDistance(position) <= CONTAINS_EPSILON_SQR;
    }

    public int GetTeleportPointCg(int index)
    {
        return _teleportPointCgs[index];
    }
}
