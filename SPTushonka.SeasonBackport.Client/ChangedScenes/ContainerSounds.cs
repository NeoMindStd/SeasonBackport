using System.Collections.Generic;
using BepInEx.Logging;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;

namespace SPTushonka.SeasonBackport.ChangedScenes;

// The UN containers only stand there with the season objects of the map
internal static class ContainerSounds
{
    private static readonly HashSet<string> _activeScenes = [];

    public static void FindActiveMaps(ManualLogSource logger)
    {
        AddMap("Lighthouse_Sound", "season14_lighthouse", logger);
        AddMap("Shoreline_Sound", "season14_shoreline", logger);
        AddMap("Woods_Sound", "season14_woods", logger);
    }

    public static void Add(MetaXRAcousticMap map)
    {
        var scene = map.gameObject.scene.name;
        if (!_activeScenes.Contains(scene))
        {
            return;
        }

        var containers = new GameObject("UN_Containers");
        containers.transform.SetParent(map.transform, false);
        // Its Awake keeps the path
        containers.SetActive(false);
        var geometry = containers.AddComponent<MetaXRAcousticGeometry>();
        geometry.relativeFilePath = $"StreamingAssets/Acoustics/{scene}/AcousticMap_UN_Containers.xrageo";
        containers.SetActive(true);
    }

    private static void AddMap(string scene, string bundle, ManualLogSource logger)
    {
        if (new PrefabBundle(bundle, logger).Exists)
        {
            _activeScenes.Add(scene);
        }
    }
}
