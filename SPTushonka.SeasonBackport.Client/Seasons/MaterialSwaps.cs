using System.Collections.Generic;
using BepInEx.Logging;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SPTushonka.SeasonBackport.Seasons;

internal sealed class MaterialSwaps(PrefabBundle bundle, ManualLogSource logger)
{
    private readonly Dictionary<int, Material> _newByOldId = [];
    private readonly HashSet<MaterialSwap> _used = [];

    public void Apply(MaterialSwap[] swaps)
    {
        Dictionary<string, List<MaterialSwap>> swapsByScene = [];
        foreach (var swap in swaps)
        {
            if (!swapsByScene.TryGetValue(swap.Scene, out var sceneSwaps))
            {
                swapsByScene[swap.Scene] = sceneSwaps = [];
            }

            sceneSwaps.Add(swap);
        }

        foreach (var (scene, sceneSwaps) in swapsByScene)
        {
            // Two scenes can use one material and only one of them changes it
            _newByOldId.Clear();
            foreach (var root in SceneManager.GetSceneByName(scene).GetRootGameObjects())
            {
                foreach (var renderer in root.GetComponentsInChildren<MeshRenderer>(true))
                {
                    Change(renderer, sceneSwaps);
                }
            }
        }

        foreach (var swap in swaps)
        {
            if (!_used.Contains(swap))
            {
                logger.LogWarning($"no object of the scene {swap.Scene} has the material {swap.Old}");
            }
        }
    }

    private void Change(MeshRenderer renderer, List<MaterialSwap> swaps)
    {
        var materials = renderer.sharedMaterials;
        var isChanged = false;
        for (var i = 0; i < materials.Length; i++)
        {
            var replacement = materials[i] == null ? null : FindNew(materials[i], swaps);
            if (replacement != null)
            {
                materials[i] = replacement;
                isChanged = true;
            }
        }

        if (isChanged)
        {
            renderer.sharedMaterials = materials;
        }
    }

    private Material FindNew(Material material, List<MaterialSwap> swaps)
    {
        var id = material.GetInstanceID();
        if (_newByOldId.TryGetValue(id, out var replacement))
        {
            return replacement;
        }

        var name = material.name;
        foreach (var swap in swaps)
        {
            if (swap.Old == name && (swap.Texture == null || HasTexture(material, swap.Texture)))
            {
                replacement = bundle.Load<Material>($"materials/{swap.New}");
                _used.Add(swap);
                break;
            }
        }

        _newByOldId[id] = replacement;
        return replacement;
    }

    private static bool HasTexture(Material material, string name)
    {
        var texture = material.mainTexture;
        return texture != null && texture.name == name;
    }
}
