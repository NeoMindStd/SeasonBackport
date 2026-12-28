using System.Collections.Generic;
using RenderStackStructure.ImpostorsStructure;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Winter;

internal sealed class DistantTrees
{
    private readonly Dictionary<ImpostorType, ImpostorType> _originals = [];

    public DistantTrees(SeasonBundle bundle)
    {
        foreach (var tree in Resources.FindObjectsOfTypeAll<ImpostorType>())
        {
            var winter = bundle.Load<ImpostorType>($"impostors/{tree.name}");
            if (winter == null)
            {
                continue;
            }

            var original = Object.Instantiate(tree);
            original.hideFlags = HideFlags.DontUnloadUnusedAsset;
            _originals[tree] = original;
            Copy(winter, tree);
            tree.Refresh(ImpostorTypeChange.Bake);
        }

        WinterFeature.Log.LogInfo($"{_originals.Count} distant trees changed");
    }

    public void Restore()
    {
        foreach (var (tree, original) in _originals)
        {
            if (tree != null)
            {
                Copy(original, tree);
            }

            Object.Destroy(original);
        }
    }

    private static void Copy(ImpostorType from, ImpostorType to)
    {
        to._albedo = from._albedo;
        to._surface = from._surface;
        to._size = from._size;
        to._width = from._width;
        to._center = from._center;
        to._contour = from._contour;
        to._hueVariation = from._hueVariation;
        to._smoothness = from._smoothness;
    }
}
