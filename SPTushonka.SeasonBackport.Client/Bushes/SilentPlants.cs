using System;
using System.Collections.Generic;
using EFT.Interactive;
using RenderStackStructure.ImpostorsStructure;
using UnityEngine;
using Object = UnityEngine.Object;

namespace SPTushonka.SeasonBackport.Bushes;

/// <summary>
///     Plants that rustle in 1.4 and have no bush trigger in this client
/// </summary>
internal static class SilentPlants
{
    private static readonly Dictionary<string, BushShape> Shapes = new()
    {
        ["plant_wolf02_Impostor"] = new BushShape("plant_wolf02_FOLIAGE", 0.4f, new Vector3(-0.076558858f, 0.20265955f, 0.025650859f)),
        ["filbert_dry01_Impostor"] = new BushShape("filbert_dry01_FOLIAGE", 1.2f, new Vector3(0.071413875f, 0.56435311f, -0.02328521f)),
        ["filbert_dry02_Impostor"] = new BushShape("filbert_dry02_FOLIAGE", 1.2f, new Vector3(-0.097185373f, 0.58562911f, 0.065192938f)),
    };

    public static void AddBushes()
    {
        var bush = Object.FindObjectOfType<TreeInteractive>();
        if (bush == null)
        {
            return;
        }

        var shapes = new Dictionary<IntPtr, BushShape>();
        foreach (var plant in Object.FindObjectsOfType<Impostor>())
        {
            var type = plant._type;
            if (type == null)
            {
                continue;
            }

            if (!shapes.TryGetValue(type.Pointer, out var shape))
            {
                Shapes.TryGetValue(type.name, out shape);
                shapes[type.Pointer] = shape;
            }

            if (shape != null && plant.transform.Find(shape.Name) == null)
            {
                Add(plant.transform, shape, bush);
            }
        }
    }

    private static void Add(Transform plant, BushShape shape, TreeInteractive bush)
    {
        var child = new GameObject(shape.Name) { layer = bush.gameObject.layer };
        child.transform.SetParent(plant, false);
        child.AddComponent<TreeInteractive>()._soundBank = bush._soundBank;
        var collider = child.AddComponent<SphereCollider>();
        collider.radius = shape.Radius;
        collider.center = shape.Center;
    }
}
