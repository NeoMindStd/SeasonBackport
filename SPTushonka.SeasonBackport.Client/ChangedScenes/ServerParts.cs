using UnityEngine;
using UnityEngine.SceneManagement;

namespace SPTushonka.SeasonBackport.ChangedScenes;

internal static class ServerParts
{
    private const string YardScene = "Sandbox_Area_04_courtyrad";
    private const string Props = "OO/PROPS";
    private const string PartName = "City_Servers_part_2_LOD0";

    public static void Turn()
    {
        var scene = SceneManager.GetSceneByName(YardScene);
        if (!scene.isLoaded)
        {
            return;
        }

        foreach (var root in scene.GetRootGameObjects())
        {
            var props = root.transform.Find(Props);
            if (props == null)
            {
                continue;
            }

            for (var i = 0; i < props.childCount; i++)
            {
                var part = props.GetChild(i).Find(PartName);
                if (part != null)
                {
                    part.localRotation = Quaternion.identity;
                }
            }
        }
    }
}
