using System.Collections.Generic;
using SPTushonka.SeasonBackport.Rendering;
using UnityEngine;
using UnityEngine.SceneManagement;
using Decal = RenderStackStructure.DecalsStructure.StaticDeferredDecal;

namespace SPTushonka.SeasonBackport.ChangedScenes;

internal static class SceneMaterials
{
    private const string CarServiceScene = "City_SW_02_LexOs_AutoService";
    private const string BrokenGlass = "glass_break";
    private const string BrokenGlassShader = "Global Fog/Transparent Reflective Specular";
    private const string TableTrim = "Lab_Table_Trim";
    private const string OliveTree = "olive_tree_LOD0";

    private static readonly string[] _tableScenes =
    [
        "Laboratory_work_zone",
        "Laboratory_Event_work_zone",
        "Factory_new",
        "Factory_Event_new",
        "Factory_Rework_Main_Building",
        "Lighthouse_Chalet",
        "City_Roads_Primorskiy",
        "Labyrinth_Area_06",
    ];

    private static readonly string[] _shaderScenes = ["City_NW_01_courtyard", "Sandbox_Area_04", "Sandbox_SL_Area_04", "Lighthouse_Light"];

    private static readonly Dictionary<string, string> _shaders = new()
    {
        [OliveTree] = "speedtree8",
        ["DecalDefCaustic"] = "causticdecal",
        ["decals_signs_slonik_RS"] = "flatdecal",
    };

    public static void Change()
    {
        var hasCarService = SceneManager.GetSceneByName(CarServiceScene).isLoaded;
        var hasTables = IsAnyLoaded(_tableScenes);
        var hasShaders = RenderProfile.Shaders != null && IsAnyLoaded(_shaderScenes);
        if (!hasCarService && !hasTables && !hasShaders)
        {
            return;
        }

        var hasDecals = false;

        foreach (var material in Resources.FindObjectsOfTypeAll<Material>())
        {
            var name = material.name;
            if (hasCarService && name == BrokenGlass)
            {
                ChangeBrokenGlass(material);
            }
            else if (hasTables && name == TableTrim)
            {
                material.SetFloat("_Specularness", 1f);
                material.SetColor("_DefVals", new Color(0.8f, 0.1f, 0f, 0f));
            }
            else if (hasShaders && _shaders.TryGetValue(name, out var shader))
            {
                material.shader = RenderProfile.Load(shader);
                hasDecals |= name != OliveTree;
            }
        }

        if (hasDecals)
        {
            RefreshDecals();
        }
    }

    // The game copied the materials of the decals when their scene was loaded
    private static void RefreshDecals()
    {
        foreach (var decal in Object.FindObjectsByType<Decal>(FindObjectsInactive.Include, FindObjectsSortMode.None))
        {
            var material = decal._material;
            if (material != null && _shaders.ContainsKey(material.name))
            {
                decal.Refresh();
            }
        }
    }

    private static void ChangeBrokenGlass(Material material)
    {
        material.shader = Shader.Find(BrokenGlassShader);
        material.SetFloat("_AlphaOffset", 0.49f);
        material.SetFloat("_DirtStrength", 13.9f);
        material.SetFloat("_GlobalReflectionStrength", 0.2f);
        material.SetFloat("_Metallic", 0.113f);
        material.SetFloat("_Smoothness", 0.323f);
    }

    private static bool IsAnyLoaded(string[] scenes)
    {
        foreach (var scene in scenes)
        {
            if (SceneManager.GetSceneByName(scene).isLoaded)
            {
                return true;
            }
        }

        return false;
    }
}
