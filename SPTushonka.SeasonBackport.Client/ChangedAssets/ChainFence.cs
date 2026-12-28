using System;
using EFT.Hideout;
using UnityEngine;

namespace SPTushonka.SeasonBackport.ChangedAssets;

/// <summary>
///     Gives the chain fences the texture of 1.4, which has its largest size only
/// </summary>
internal static class ChainFence
{
    private const string FenceTexture = "chain_fence";
    private const string LighthouseGrid = "Lighthouse_grid_rust";

    public static void ChangeScenes()
    {
        foreach (var material in Resources.FindObjectsOfTypeAll<Material>())
        {
            var name = material.name;
            if (name == LighthouseGrid || name.Contains(FenceTexture, StringComparison.OrdinalIgnoreCase))
            {
                Change(material);
            }
        }
    }

    public static void ChangeStyle(StashItemModel style)
    {
        foreach (var renderer in style.GetComponentsInChildren<Renderer>(true))
        {
            foreach (var material in renderer.sharedMaterials)
            {
                if (material != null && material.name.Contains(FenceTexture))
                {
                    Change(material);
                }
            }
        }
    }

    private static void Change(Material material)
    {
        var texture = material.mainTexture;
        if (texture != null && texture.name == FenceTexture)
        {
            material.mainTexture = ChangedAssetsFeature.Bundle.Load<Texture2D>(FenceTexture);
        }
    }
}
