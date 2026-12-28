using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using Audio.AmbientSubsystem;
using BepInEx.Logging;
using EFT.EnvironmentEffect;
using EFT.Interactive;
using RenderStackStructure.DetailsStructure;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SPTushonka.SeasonBackport.Seasons;

internal static class SeasonsFeature
{
    private static readonly Dictionary<string, PrefabBundle> _bundles = [];
    private static readonly Dictionary<string, PrefabBundle> _grass = [];
    private static PrefabBundle _sharedAssets;
    private static SeasonMap[] _maps;
    private static BotMap[] _botMaps;
    private static SoundMap[] _soundMaps;
    private static SceneChanges _changes;
    private static GameObject _placed;
    private static ManualLogSource _logger;

    public static PrefabBundle SharedAssets
    {
        get { return _sharedAssets; }
    }

    public static void Enable(ManualLogSource logger)
    {
        _logger = logger;
        _sharedAssets = new PrefabBundle("season14_shared", logger);
        _maps = Read<SeasonMap[]>("maps");
        _botMaps = Read<BotMap[]>("bots");
        _soundMaps = Read<SoundMap[]>("sounds");
        _changes = SceneChanges.Load();
        foreach (var map in _maps)
        {
            var bundle = new PrefabBundle(map.Bundle, logger, _sharedAssets);
            _bundles.Add(map.Bundle, bundle);
            foreach (var data in map.Grass)
            {
                _grass.Add(data, bundle);
            }
        }

        foreach (var map in _soundMaps)
        {
            _bundles.Add(map.Bundle, new PrefabBundle(map.Bundle, logger));
        }

        new SeasonObjectsPatch().Enable();
        new BotScenePatch().Enable();
        new GrassPatch().Enable();
        new RoofCellsPatch().Enable();
        new SoundRoutesPatch().Enable();
    }

    public static void Place()
    {
        foreach (var map in _maps)
        {
            var scene = SceneManager.GetSceneByName(map.Scene);
            if (scene.isLoaded)
            {
                Place(map, scene);
            }
        }

        if (_placed != null)
        {
            PlaceSoundRooms();
        }

        _changes.Apply(_sharedAssets, _logger);
    }

    public static PrefabBundle GetBundle(string name)
    {
        return _bundles[name];
    }

    public static void PlaceBots()
    {
        if (_placed == null)
        {
            return;
        }

        foreach (var map in _botMaps)
        {
            var scene = SceneManager.GetSceneByName(map.Scene);
            if (scene.isLoaded)
            {
                BotScene.Replace(map, scene, _logger);
            }
        }
    }

    public static DetailBakeData FindGrass(DetailBakeData data)
    {
        if (data == null || !_grass.TryGetValue(data.name, out var bundle))
        {
            return data;
        }

        var changed = bundle.Load<DetailBakeData>($"grass/{data.name}");
        return changed == null ? data : changed;
    }

    private static T Read<T>(string name)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream($"Seasons.{name}.json");
        return JsonSerializer.Deserialize<T>(stream, JsonSerializerOptions.Web);
    }

    private static void PlaceSoundRooms()
    {
        foreach (var map in _soundMaps)
        {
            var scene = SceneManager.GetSceneByName(map.Scene);
            if (scene.isLoaded)
            {
                SoundRooms.Replace(_bundles[map.Bundle], scene, _logger);
            }
        }
    }

    private static void Place(SeasonMap map, Scene scene)
    {
        var objects = _bundles[map.Bundle].Create(map.Prefab, null);
        if (objects == null)
        {
            _logger.LogError($"the season objects of {map.Scene} are missing");
            return;
        }

        SceneManager.MoveGameObjectToScene(objects, scene);
        _placed = objects;
        foreach (var patch in map.Ground)
        {
            if (!Ground.Apply(patch))
            {
                _logger.LogWarning($"the terrain {patch.Terrain} is not in the scene {patch.Scene}");
            }
        }

        foreach (var prop in map.Replaced)
        {
            SetActive(prop, false);
        }

        foreach (var prop in map.Shown)
        {
            SetActive(prop, true);
        }

        foreach (var group in map.Removed)
        {
            // The game takes the first group of the season and also finds hidden ones
            Object.DestroyImmediate(SceneSearch.Find(group, _logger));
        }

        AddIndoorZones(objects);
        Attach(objects.transform, map.Attached);
        new MaterialSwaps(_bundles[map.Bundle], _logger).Apply(map.Materials);
        foreach (var door in map.Doors)
        {
            var target = SceneSearch.Find(door, _logger);
            if (target != null)
            {
                target.GetComponent<WorldInteractiveObject>().OpenAngle = door.OpenAngle;
            }
        }

        foreach (var change in map.Switched)
        {
            Switch(change);
        }

        foreach (var prop in map.Moved)
        {
            Move(prop);
        }
    }

    private static void Move(MovedProp prop)
    {
        var target = SceneSearch.Find(prop, _logger);
        if (target == null)
        {
            return;
        }

        // Decals only read their place when they are switched on
        var isActive = target.activeSelf;
        target.SetActive(false);
        var position = new Vector3(prop.NewPosition[0], prop.NewPosition[1], prop.NewPosition[2]);
        var rotation = new Quaternion(prop.NewRotation[0], prop.NewRotation[1], prop.NewRotation[2], prop.NewRotation[3]);
        target.transform.SetPositionAndRotation(position, rotation);
        target.transform.localScale = new Vector3(prop.NewScale[0], prop.NewScale[1], prop.NewScale[2]);
        target.SetActive(isActive);
    }

    private static void SetActive(SceneObject prop, bool isActive)
    {
        var target = SceneSearch.Find(prop, _logger);
        if (target != null)
        {
            target.SetActive(isActive);
        }
    }

    private static void Attach(Transform prefab, AttachedProp[] attached)
    {
        // The indices count from the untouched prefab
        var props = new Transform[attached.Length];
        for (var i = 0; i < attached.Length; i++)
        {
            props[i] = prefab.GetChild(attached[i].Index);
        }

        for (var i = 0; i < attached.Length; i++)
        {
            var parent = SceneSearch.Find(attached[i], _logger);
            if (parent != null)
            {
                props[i].SetParent(parent.transform, false);
                AddSound(props[i], parent);
            }
        }
    }

    private static void AddSound(Transform prop, GameObject parent)
    {
        var player = prop.GetComponent<LoopAmbientSoundPlayer>();
        if (player == null)
        {
            return;
        }

        // The group looked for its sounds when the scene loaded
        var group = parent.GetComponent<AmbientSoundPlayerGroup>();
        group._soundPlayers.Add(player);
        player.SetMixerGroup(group._outputMixerGroup);
        if (group.IsPlaying)
        {
            player.Play();
        }
    }

    private static void AddIndoorZones(GameObject objects)
    {
        var zones = objects.GetComponentsInChildren<IndoorTrigger>(true);
        if (zones.Length == 0)
        {
            return;
        }

        var group = Object.FindObjectOfType<EnvironmentManagerBase>().GetComponentInChildren<TriggerGroup>();
        foreach (var zone in zones)
        {
            zone.AreaAutoId = 0;
            group._childrenTriggers.Add(zone);
            group.EncapsulateBounds(zone.Bounds);
        }
    }

    private static void Switch(SwitchedComponent change)
    {
        var target = SceneSearch.Find(change, _logger);
        if (target == null)
        {
            return;
        }

        // Two classes are called VolumetricLight and a search by name takes the wrong one
        foreach (var component in target.GetComponents<Component>())
        {
            if (component == null || component.GetIl2CppType().Name != change.Component)
            {
                continue;
            }

            SetEnabled(component, change.Enabled);
            return;
        }

        _logger.LogWarning($"{string.Join('/', change.Path)} in {change.Scene} has no {change.Component}");
    }

    private static void SetEnabled(Component component, bool isEnabled)
    {
        var renderer = component.TryCast<Renderer>();
        if (renderer != null)
        {
            renderer.enabled = isEnabled;
            return;
        }

        component.Cast<Behaviour>().enabled = isEnabled;
    }
}
