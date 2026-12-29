using Audio.SpatialSystem;
using Audio.SpatialSystem.Data;
using BepInEx.Logging;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppSystem.Collections;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.IO;
using Il2CppSystem.Threading;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SPTushonka.SeasonBackport.Seasons;

internal static class SoundRooms
{
    private const string Root = "SpatialAudioSystem";
    private const int SettingsSize = 24;

    private static Il2CppStructArray<byte> _routes;
    private static SpatialAudioLocationInfo _limits;
    private static Scene _scene;

    public static void Replace(PrefabBundle bundle, Scene scene, ManualLogSource logger)
    {
        var routes = bundle.Load<TextAsset>("routes");
        if (routes == null)
        {
            logger.LogError($"the sound rooms of {scene.name} are missing");
            return;
        }

        // The old group clears the list of groups when it goes, so it has to go first
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.name == Root)
            {
                Object.DestroyImmediate(root);
            }
        }

        var rooms = bundle.Create("rooms", null);
        rooms.name = Root;
        SceneManager.MoveGameObjectToScene(rooms, scene);
        _routes = routes.bytes;
        Resources.UnloadAsset(routes);
        _limits = rooms.GetComponentInChildren<SpatialAudioSystem>(true)._locationInfo;
        _scene = scene;
    }

    public static void AddRoutes(SpatialAudioDataContainer container)
    {
        if (_routes == null || !_scene.isLoaded)
        {
            return;
        }

        var file = new BinaryReader(new MemoryStream(_routes));
        _routes = null;
        var isWhole = file.ReadBoolean();
        if (isWhole)
        {
            container.RoomPairsByID.Clear();
            container.RelevantRoomPairsByRoomID.Clear();
            container._pendingRoutes.Clear();
        }

        var reader = new AudioBakeDataReader();
        Finish(reader.ReadRoomPairs(file, container, CancellationToken.None, null));
        Finish(reader.ReadRoutesAwareRoomItems(file, container, CancellationToken.None, new HashSet<uint>(), null));
        Finish(reader.ReadRoutesByRoomPairIDItems(file, container, CancellationToken.None, null));
        file.ReadBytes(SettingsSize);
        container.roomPairMaxRoutesCapacity = file.ReadUInt32();
        container.roomPairMaxPortalsCapacity = file.ReadUInt32();
        // The game sizes its route buffers with these limits and writes past the end when a room pair has more routes
        _limits.maxRoutesCount = System.Math.Max(_limits.maxRoutesCount, container.roomPairMaxRoutesCapacity);
        _limits.maxRoutePortalsCount = System.Math.Max(_limits.maxRoutePortalsCount, container.roomPairMaxPortalsCapacity);
    }

    private static void Finish(IEnumerator steps)
    {
        while (steps.MoveNext()) { }
    }
}
