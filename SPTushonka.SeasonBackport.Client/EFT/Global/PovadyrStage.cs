using System;
using System.Collections.Generic;
using EFT;
using SPTushonka.SeasonBackport.Povodyr;
using UnityEngine;

internal sealed class PovadyrStage(SceneStage data)
{
    private readonly List<Player> _inside = [];

    public string EventId { get; } = data.EventId;
    public AIPlaceInfoPovadyrPhantom Area { get; } = new(data);
    public bool BossDoFight { get; set; } = data.BossDoFight;
    public int MaxPhantoms { get; set; } = data.MaxPhantoms;
    public int MaxFollowers { get; set; } = data.MaxFollowers;
    public int SpawnRequestCount { get; set; } = data.SpawnRequestCount;
    public int MaxFollowerRespawns { get; set; } = data.MaxFollowerRespawns;
    public int FollowersRespawned { get; private set; }

    public int FollowerRespawnsLeft
    {
        get { return MaxFollowerRespawns < 0 ? int.MaxValue : Math.Max(0, MaxFollowerRespawns - FollowersRespawned); }
    }

    public bool HasEnemies
    {
        get { return _inside.Exists(AIPlaceInfoPovadyrPhantom.IsPovadyrEnemy); }
    }

    public void AddFollowersRespawned(int count)
    {
        FollowersRespawned += count;
    }

    public void AddTrigger(AIPlaceInfo trigger)
    {
        trigger.add_OnPlayerEnter((Action<Player>)_inside.Add);
        trigger.add_OnPlayerExit((Action<Player>)OnPlayerExit);
    }

    public List<Vector3> CopyEnemyPositions()
    {
        List<Vector3> positions = [];
        List<IntPtr> seen = [];
        foreach (var player in _inside)
        {
            if (AIPlaceInfoPovadyrPhantom.IsPovadyrEnemy(player) && !seen.Contains(player.Pointer))
            {
                seen.Add(player.Pointer);
                positions.Add(player.Position);
            }
        }

        return positions;
    }

    private void OnPlayerExit(Player player)
    {
        var index = _inside.FindIndex(known => known == player);
        if (index >= 0)
        {
            _inside.RemoveAt(index);
        }
    }
}
