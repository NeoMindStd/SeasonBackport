using System.Reflection;
using System.Text.Json;
using Audio.AmbientSubsystem;
using BepInEx.Logging;
using EFT.Ballistics;
using EFT.Interactive;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Seasons;

/// <summary>Small changes in scenes that have no season objects</summary>
/// <param name="Gates">The gates of a car exit that vanish once they are closed</param>
public sealed record SceneChanges(ColliderValues[] Colliders, RendererMaterial[] Materials, SoundValues[] Sounds, SceneObject[] Gates)
{
    public static SceneChanges Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Seasons.changes.json");
        return JsonSerializer.Deserialize<SceneChanges>(stream, JsonSerializerOptions.Web);
    }

    internal void Apply(PrefabBundle sharedAssets, ManualLogSource logger)
    {
        foreach (var change in Colliders)
        {
            var target = SceneSearch.Find(change, logger);
            if (target == null)
            {
                continue;
            }

            target.layer = change.Layer;
            if (change.Values == null)
            {
                continue;
            }

            var collider = target.GetComponent<BallisticCollider>();
            collider.PenetrationChance = change.Values[0];
            collider.RicochetChance = change.Values[1];
            collider.FragmentationChance = change.Values[2];
        }

        foreach (var change in Materials)
        {
            var target = SceneSearch.Find(change, logger);
            if (target == null)
            {
                continue;
            }

            var renderer = target.GetComponent<MeshRenderer>();
            var materials = renderer.sharedMaterials;
            materials[change.Index] = sharedAssets.Load<Material>($"materials/{change.New}");
            renderer.sharedMaterials = materials;
        }

        foreach (var change in Sounds)
        {
            var target = SceneSearch.Find(change, logger);
            if (target == null)
            {
                continue;
            }

            var player = target.GetComponent<LoopAmbientSoundPlayer>();
            player._volume = change.Volume;
            player._maxDistance = change.MaxDistance;
            player.ScaleMaxDistance(0f);
        }

        foreach (var gate in Gates)
        {
            var target = SceneSearch.Find(gate, logger);
            if (target != null)
            {
                target.GetComponent<ExfiltrationDoor>().DisableWhenClosed = true;
            }
        }
    }
}
