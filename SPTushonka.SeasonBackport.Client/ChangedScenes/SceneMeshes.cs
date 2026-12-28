using UnityEngine;
using UnityEngine.SceneManagement;

namespace SPTushonka.SeasonBackport.ChangedScenes;

internal static class SceneMeshes
{
    private const string RoadFenceWire = "Road_Fance_02_Fance_BALLISTIC_Metalthin";
    private const string Trailer = "Trailer_01_COLLIDER";
    private const string LabyrinthSubject = "TerraGroup_experimental_subjects_03_COLLIDER";
    private const string LighthouseRoad = "Lighthouse_small_road_01_new";

    private static readonly string[] _roadFenceScenes =
    [
        "City_SE_03_Cinema_Street",
        "City_SW_01_B_courtyard",
        "City_Roads_Underground",
        "Sandbox_bottom_area",
        "Sandbox_roads",
        "Sandbox_Area_01_courtyard",
        "Sandbox_Area_04_courtyrad",
        "Sandbox_Area_05_courtyard",
        "Sandbox_Area_08_courtyard",
        "Sandbox_background_01",
        "Sandbox_SL_Area_04_courtyrad",
        "Sandbox_SL_Area_05_courtyard",
        "Sandbox_SL_background_01",
        "Sandbox_SL_roads",
        "Terminal_Area_02_BulkCargo_A_Courtyard",
        "Terminal_Area_04_MarineStation_Courtyard",
        "Terminal_Area_05_Administration_Courtyard",
    ];

    private static readonly string[] _trailerScenes =
    [
        "Shoreline_East",
        "City_Roads_Primorskiy",
        "Sandbox_bottom_area",
        "Sandbox_roads",
        "Terminal_Area_04_MarineStation_Courtyard",
        "Terminal_Area_05_Administration_Courtyard",
        "Terminal_Area_08_BulkCargo_B_Courtyard",
        "Terminal_Area_09_ContainerPort_B_Courtyard",
    ];

    public static void Change()
    {
        ChangeColliders(RoadFenceWire, _roadFenceScenes);
        ChangeColliders(Trailer, _trailerScenes);
        ChangeColliders(LabyrinthSubject, ["Labyrinth_Area_06"]);
        ChangeRoad();
    }

    private static void ChangeColliders(string name, string[] scenes)
    {
        Mesh mesh = null;
        foreach (var sceneName in scenes)
        {
            var scene = SceneManager.GetSceneByName(sceneName);
            if (!scene.isLoaded)
            {
                continue;
            }

            foreach (var root in scene.GetRootGameObjects())
            {
                foreach (var collider in root.GetComponentsInChildren<MeshCollider>(true))
                {
                    if (!HasName(collider.sharedMesh, name))
                    {
                        continue;
                    }

                    if (mesh == null)
                    {
                        mesh = MeshData.Load(name);
                    }

                    // A convex collider bakes its new mesh as a closed block
                    collider.convex = false;
                    collider.sharedMesh = mesh;
                    collider.enabled = true;
                }
            }
        }
    }

    private static void ChangeRoad()
    {
        var scene = SceneManager.GetSceneByName("Lighthouse_Roads");
        if (!scene.isLoaded)
        {
            return;
        }

        foreach (var root in scene.GetRootGameObjects())
        {
            foreach (var road in root.GetComponentsInChildren<RoadSplineGenerator>(true))
            {
                var filter = road.GetComponent<MeshFilter>();
                if (filter != null && HasName(filter.sharedMesh, LighthouseRoad))
                {
                    filter.sharedMesh = MeshData.Load(LighthouseRoad);
                }
            }
        }
    }

    private static bool HasName(Mesh mesh, string name)
    {
        return mesh != null && mesh.name == name;
    }
}
