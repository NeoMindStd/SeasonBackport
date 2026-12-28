using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using RenderStackStructure.Core;
using RenderStackStructure.Data;
using RenderStackStructure.DecalsStructure;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using Systems.Effects;
using UnityEngine;
using UnityEngine.Rendering;

namespace SPTushonka.SeasonBackport.Rendering;

/// <summary>
///     Adds the dynamic decals of 1.4 to the decal feature of the game
/// </summary>
internal static class ImpactDecals
{
    private const string PointName = "DynamicDecals";
    private const string FactoryEvent = "Factory Event Static Sky";

    // Snow lies on the static decals of a map, traces of a fight lie on the snow
    private static readonly string[] PointOrder = ["WaterSurface", "Wetting", "StaticDecals", "Snow"];

    private static readonly Dictionary<IntPtr, DynamicDecals> Features = [];
    private static readonly Dictionary<IntPtr, DynamicDecalsRenderer> Renderers = [];
    private static InjectionPoint _point;
    private static PrefabBundle _bundle;
    private static string _blood;

    /// <summary>
    ///     Decals of the raid that runs, null outside of one
    /// </summary>
    public static DynamicDecals Current { get; private set; }

    /// <summary>
    ///     Gives the decals their place in the frame and picks the blood of the map
    /// </summary>
    public static void Prepare(Profile profile, PrefabBundle bundle)
    {
        _bundle = bundle;
        _blood = profile.name == FactoryEvent ? "_FactoryEvent" : "";
        foreach (var data in profile._orderProfile._collections)
        {
            if (data._cameraEvent == CameraEvent.BeforeReflections)
            {
                SetPoint(data);
            }
        }
    }

    public static void Add(Decals feature)
    {
        var sampler = feature.Profile.SamplerState;
        Current = new DynamicDecals(sampler, sampler.MipMapBias, CreateSet());
        Features[feature.Pointer] = Current;
    }

    public static void Update(Decals feature)
    {
        if (Features.TryGetValue(feature.Pointer, out var decals))
        {
            decals.LateUpdate();
        }
    }

    public static void Remove(Decals feature)
    {
        if (!Features.Remove(feature.Pointer, out var decals))
        {
            return;
        }

        decals.Dispose();
        if (Current == decals)
        {
            Current = null;
        }
    }

    public static void AddRenderer(Decals feature, DecalsRenderer renderer)
    {
        if (Features.TryGetValue(feature.Pointer, out var decals))
        {
            Renderers[renderer.Pointer] = new DynamicDecalsRenderer(renderer, decals, _point);
        }
    }

    public static bool TryGetRenderer(DecalsRenderer renderer, out DynamicDecalsRenderer dynamicRenderer)
    {
        return Renderers.TryGetValue(renderer.Pointer, out dynamicRenderer);
    }

    public static void RemoveRenderer(DecalsRenderer renderer)
    {
        if (Renderers.Remove(renderer.Pointer, out var dynamicRenderer))
        {
            dynamicRenderer.Dispose();
        }
    }

    private static void SetPoint(InjectionEventData data)
    {
        var sorted = new Il2CppReferenceArray<InjectionPoint>(PointOrder.Length + 1);
        foreach (var point in data._points)
        {
            // End of the Line brings the order of 1.4 with it, and a changed profile stays in memory between raids
            if (point.name == PointName)
            {
                _point = point;
                return;
            }

            sorted[Array.IndexOf(PointOrder, point.name)] = point;
        }

        _point = ScriptableObject.CreateInstance<InjectionPoint>();
        _point.name = PointName;
        _point.hideFlags = HideFlags.HideAndDontSave;
        sorted[PointOrder.Length] = _point;
        data._points = sorted;
    }

    private static DynamicDecalSet CreateSet()
    {
        return new DynamicDecalSet
        {
            StackLimit = 3,
            StackRadiusScale = 1f,
            FallbackId = 0,
            Groups =
            [
                new DynamicDecalGroup
                {
                    Name = "Impacts",
                    Capacity = 200,
                    Decals =
                    [
                        Impact("Concrete", [1, 5, 21], "DecalDefConcreteDyn_RS", 0.08f, 0.265f, 0.1f, 2),
                        Impact("Glass", [10], "DecalDefGlassDyn_RS", 0.18f, 0.3f, 0.1f, 1),
                        Impact("Metal", [12, 16, 17], "DecalDefMetalDyn_RS", 0.1f, 0.12f, 0.1f, 1),
                        Impact("Soil", [22, 23], "DecalDefSoilDyn_RS", 0.1f, 0.3f, 0.1f, 1),
                        Impact("Wood", [3, 27, 28], "DecalDefWoodDyn_RS", 0.1f, 0.16f, 0.1f, 1),
                        Impact("Plastic", [20], "DecalDefPlasticDyn_RS", 0.12f, 0.2f, 0.1f, 1),
                        new DynamicDecalDefinition
                        {
                            Name = "Default",
                            Ids = [0],
                            Material = LoadMaterial("DecalDefDefaultDyn_RS"),
                            SizeRange = new Vector2(0.8f, 0.8f),
                            Depth = 0.2f,
                        },
                    ],
                },
                new DynamicDecalGroup
                {
                    Name = "Grenades",
                    Capacity = 50,
                    Decals = [Impact("Grenade", [DynamicDecalsManager.GrenadeId], "DecalDefGrenadeDyn_RS", 0.8f, 0.8f, 1.4f, 1)],
                },
                new DynamicDecalGroup
                {
                    Name = "Blood",
                    Capacity = 200,
                    Decals =
                    [
                        Impact(
                            "Environment Blood",
                            [DynamicDecalsManager.EnvironmentBloodId],
                            $"DecaDeflEnvBloodDyn{_blood}_RS",
                            0.45f,
                            0.6333f,
                            0.2f,
                            2
                        ),
                        Impact("Bleeding", [DynamicDecalsManager.BleedingId], $"DecalDefBleedingDyn{_blood}_RS", 0.6f, 0.8f, 0.2f, 2),
                    ],
                },
            ],
        };
    }

    private static DynamicDecalDefinition Impact(
        string name,
        int[] ids,
        string material,
        float minSide,
        float maxSide,
        float depth,
        int tiles
    )
    {
        return new DynamicDecalDefinition
        {
            Name = name,
            Ids = ids,
            Material = LoadMaterial(material),
            SizeRange = new Vector2(minSide, maxSide),
            Depth = depth,
            TileColumns = tiles,
            TileRows = tiles,
            RandomRotation = true,
        };
    }

    private static Material LoadMaterial(string name)
    {
        return _bundle.Load<Material>($"decals/{name}");
    }
}
