using System.Collections.Generic;
using EFT.Ballistics;
using UnityEngine;
using UnityEngine.Rendering;

namespace SPTushonka.SeasonBackport.ChangedScenes;

internal sealed class PropParts(Dictionary<string, MeshData> shapes)
{
    private const string ShadowMaterial = "SHADOW_TRUE";

    private readonly Dictionary<string, Mesh> _meshes = [];
    private Material _shadowMaterial;

    public void Add(GameObject prop, PropPart part)
    {
        var added = new GameObject(part.Name) { layer = part.Layer };
        added.SetActive(false);
        added.transform.SetParent(prop.transform, false);
        if (part.Rotation != null)
        {
            added.transform.localRotation = new Quaternion(part.Rotation[0], part.Rotation[1], part.Rotation[2], part.Rotation[3]);
        }

        var mesh = part.Mesh == null ? prop.transform.Find(part.MeshOf).GetComponent<MeshCollider>().sharedMesh : GetMesh(part.Mesh);
        if (part.IsShadow)
        {
            AddShadow(prop, added, mesh);
        }
        else
        {
            AddCollider(added, part, mesh);
        }

        added.SetActive(true);
    }

    private static void AddCollider(GameObject added, PropPart part, Mesh mesh)
    {
        var collider = added.AddComponent<MeshCollider>();
        collider.convex = part.IsConvex;
        collider.sharedMesh = mesh;
        if (part.Bullets == null)
        {
            return;
        }

        var surface = added.AddComponent<BallisticCollider>();
        surface._presetId = part.Bullets.Preset;
        surface._typeOfMaterial = part.Bullets.Material;
        surface.PenetrationLevel = part.Bullets.Level;
        surface.PenetrationChance = part.Bullets.Chances[0];
        surface.RicochetChance = part.Bullets.Chances[1];
        surface.FragmentationChance = part.Bullets.Chances[2];
        surface.TrajectoryDeviationChance = part.Bullets.Chances[3];
        surface.TrajectoryDeviation = part.Bullets.Chances[4];
    }

    private void AddShadow(GameObject prop, GameObject added, Mesh mesh)
    {
        added.AddComponent<MeshFilter>().sharedMesh = mesh;
        var renderer = added.AddComponent<MeshRenderer>();
        renderer.sharedMaterial = GetShadowMaterial();
        renderer.shadowCastingMode = ShadowCastingMode.ShadowsOnly;
        renderer.receiveShadows = false;
        renderer.lightProbeUsage = LightProbeUsage.Off;
        renderer.reflectionProbeUsage = ReflectionProbeUsage.Off;

        var group = prop.GetComponent<LODGroup>();
        if (group == null)
        {
            return;
        }

        var lods = group.GetLODs();
        var nearest = lods[0];
        nearest.renderers = new Renderer[] { nearest.renderers[0], renderer };
        lods[0] = nearest;
        group.SetLODs(lods);
    }

    private Mesh GetMesh(string name)
    {
        if (!_meshes.TryGetValue(name, out var mesh))
        {
            _meshes[name] = mesh = shapes[name].Create(name);
        }

        return mesh;
    }

    private Material GetShadowMaterial()
    {
        if (_shadowMaterial != null)
        {
            return _shadowMaterial;
        }

        foreach (var material in Resources.FindObjectsOfTypeAll<Material>())
        {
            if (material.name == ShadowMaterial)
            {
                _shadowMaterial = material;
                break;
            }
        }

        return _shadowMaterial;
    }
}
