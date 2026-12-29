using System.Collections.Generic;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using Unity.AI.Navigation;
using UnityEngine;
using UnityEngine.AI;
using UnityEngine.SceneManagement;

namespace SPTushonka.SeasonBackport.Seasons;

internal static class BotScene
{
    public static void Replace(BotMap map, Scene scene, ManualLogSource logger)
    {
        var bundle = new PrefabBundle(map.Bundle, logger);
        var prefab = bundle.Load<GameObject>("bots");
        if (prefab == null)
        {
            logger.LogError($"the bot data of {map.Scene} is missing");
            return;
        }

        try
        {
            Replace(map, scene, bundle, prefab);
        }
        finally
        {
            bundle.Release();
        }
    }

    private static void Replace(BotMap map, Scene scene, PrefabBundle bundle, GameObject prefab)
    {
        foreach (var root in scene.GetRootGameObjects())
        {
            if (prefab.transform.Find(root.name) != null)
            {
                Object.DestroyImmediate(root);
            }
        }

        var objects = Object.Instantiate(prefab);
        SceneManager.MoveGameObjectToScene(objects, scene);
        ReplaceCovers(bundle, objects);
        var zones = ReplaceWays(bundle);
        var clusters = objects.GetComponentInChildren<AIPatrolsData>().LootPointClusters;
        for (var i = 0; i < map.LootZones.Length; i++)
        {
            if (map.LootZones[i] != null)
            {
                clusters[i]._botZone = zones[map.LootZones[i]];
            }
        }

        foreach (var place in Object.FindObjectsOfType<AIPlaceInfo>(true))
        {
            if (map.PlaceGroups.TryGetValue(place.name, out var group))
            {
                place.ConnectionGroupId = group;
            }
        }

        ReplaceNavMesh(bundle);
    }

    private static void ReplaceCovers(PrefabBundle bundle, GameObject objects)
    {
        var covers = Object.FindObjectOfType<AICoversData>();
        var loaded = bundle.Load<GameObject>("covers").GetComponentInChildren<AICoversData>(true);
        covers.Points = loaded.Points;
        covers.Ways = loaded.Ways;
        covers._lastId = loaded._lastId;
        // The game links all other parts itself
        covers.EntranceInfo = objects.GetComponentInChildren<BotZoneEntranceInfo>();
        BotVoxels.Replace(Object.FindObjectOfType<AIVoxelesData>(), bundle.Load<TextAsset>("voxels").bytes);
    }

    private static Dictionary<string, BotZone> ReplaceWays(PrefabBundle bundle)
    {
        Dictionary<string, BotZone> zones = [];
        foreach (var zone in Object.FindObjectsOfType<BotZone>(true))
        {
            zones[zone.name] = zone;
            var ways = bundle.Create(zone.name, null);
            if (ways == null)
            {
                continue;
            }

            foreach (var way in zone._patrolWays)
            {
                Object.DestroyImmediate(way.gameObject);
            }

            ways.transform.SetParent(zone.transform);
            zone._patrolWays = new Il2CppReferenceArray<PatrolWay>(ways.GetComponentsInChildren<PatrolWay>(true));
        }

        return zones;
    }

    private static void ReplaceNavMesh(PrefabBundle bundle)
    {
        foreach (var surface in Object.FindObjectsOfType<NavMeshSurface>())
        {
            var data = bundle.Load<NavMeshData>($"navmesh/{surface.navMeshData.name}");
            if (data == null)
            {
                continue;
            }

            surface.RemoveData();
            surface.navMeshData = data;
            surface.AddData();
        }
    }
}
