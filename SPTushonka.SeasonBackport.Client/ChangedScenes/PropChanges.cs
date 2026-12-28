using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using BepInEx.Logging;
using SPTushonka.SeasonBackport.Seasons;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace SPTushonka.SeasonBackport.ChangedScenes;

/// <param name="Kinds">The new parts of a prop by the name of its kind</param>
/// <param name="ShadowsOnly">Renderers that only cast a shadow</param>
/// <param name="Plants">The materials that keep indoor plants in summer</param>
public sealed record PropChanges(
    Dictionary<string, MeshData> Shapes,
    Dictionary<string, PropPart[]> Kinds,
    ChangedProp[] Props,
    SceneWall[] Walls,
    MovedProp[] Moved,
    SceneObject[] ShadowsOnly,
    SceneChanges Changes,
    MaterialSwap[] Plants
)
{
    private const string PlantsBundle = "season14_sandbox";

    public static void Apply(ManualLogSource logger)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("ChangedScenes.props.json");
        JsonSerializer.Deserialize<PropChanges>(stream, JsonSerializerOptions.Web).ChangeScenes(logger);
    }

    private void ChangeScenes(ManualLogSource logger)
    {
        var parts = new PropParts(Shapes);
        foreach (var change in Props)
        {
            var prop = SceneSearch.Find(change, logger);
            if (prop == null)
            {
                continue;
            }

            foreach (var part in Kinds[change.Kind])
            {
                parts.Add(prop, part);
            }
        }

        foreach (var wall in Walls)
        {
            var parent = SceneSearch.Find(wall, logger);
            if (parent != null)
            {
                AddWall(parent.transform, wall);
            }
        }

        foreach (var change in Moved)
        {
            var prop = SceneSearch.Find(change, logger);
            if (prop != null)
            {
                prop.transform.SetPositionAndRotation(GetVector(change.NewPosition), GetRotation(change.NewRotation));
            }
        }

        foreach (var change in ShadowsOnly)
        {
            var prop = SceneSearch.Find(change, logger);
            if (prop != null)
            {
                prop.GetComponent<MeshRenderer>().shadowCastingMode = ShadowCastingMode.ShadowsOnly;
            }
        }

        Changes.Apply(SeasonsFeature.SharedAssets, logger);
        if (SceneManager.GetSceneByName(Plants[0].Scene).isLoaded)
        {
            new MaterialSwaps(SeasonsFeature.GetBundle(PlantsBundle), logger).Apply(Plants);
        }
    }

    private static void AddWall(Transform parent, SceneWall wall)
    {
        var added = new GameObject(wall.Name) { layer = wall.Layer };
        added.transform.SetParent(parent, false);
        added.transform.SetLocalPositionAndRotation(GetVector(wall.Place), GetRotation(wall.Rotation));
        var collider = added.AddComponent<BoxCollider>();
        collider.size = GetVector(wall.Size);
        collider.center = GetVector(wall.Center);
    }

    private static Vector3 GetVector(float[] values)
    {
        return new Vector3(values[0], values[1], values[2]);
    }

    private static Quaternion GetRotation(float[] values)
    {
        return new Quaternion(values[0], values[1], values[2], values[3]);
    }
}
