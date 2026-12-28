using System;
using System.Collections.Generic;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SPTushonka.SeasonBackport.Winter;

internal sealed class SeasonMaterials
{
    private const string Folder = "materials/";
    private const string InstanceSuffix = " (Instance)";
    private const string None = "-";

    private static readonly int MainTexture = Shader.PropertyToID("_MainTex");
    private static readonly int DetailTexture = Shader.PropertyToID("_DetailTex");
    private static readonly int WindQuality = Shader.PropertyToID("_WindQuality");

    private readonly Dictionary<Material, Material> _originals = [];

    public SeasonMaterials(SeasonBundle bundle)
    {
        var names = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var asset in bundle.Assets)
        {
            if (asset.StartsWith(Folder, StringComparison.Ordinal))
            {
                names.Add(asset.Split('/')[1]);
            }
        }

        foreach (var material in Resources.FindObjectsOfTypeAll<Material>())
        {
            var name = material.name.Replace(InstanceSuffix, string.Empty);
            if (!names.Contains(name))
            {
                continue;
            }

            var winter = bundle.Load<Material>(GetAsset(name, material));
            if (winter == null)
            {
                continue;
            }

            _originals[material] = new Material(material) { hideFlags = HideFlags.DontUnloadUnusedAsset };
            material.CopyPropertiesFromMaterial(winter);
        }

        WinterFeature.Log.LogInfo($"{_originals.Count} materials changed");
    }

    public void Restore()
    {
        foreach (var (material, original) in _originals)
        {
            if (material != null)
            {
                material.CopyPropertiesFromMaterial(original);
            }

            Object.Destroy(original);
        }
    }

    // Several materials share a name. Their textures and wind quality tell them apart
    private static string GetAsset(string name, Material material)
    {
        var wind = material.HasProperty(WindQuality) ? ((int)material.GetFloat(WindQuality)).ToString() : None;
        return $"{Folder}{name}/{GetTexture(material, MainTexture)}/{GetTexture(material, DetailTexture)}/{wind}";
    }

    private static string GetTexture(Material material, int property)
    {
        var texture = material.HasProperty(property) ? material.GetTexture(property) : null;
        return texture == null ? None : texture.name;
    }
}
