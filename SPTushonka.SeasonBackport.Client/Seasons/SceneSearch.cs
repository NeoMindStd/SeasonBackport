using BepInEx.Logging;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace SPTushonka.SeasonBackport.Seasons;

internal static class SceneSearch
{
    private const float SamePlace = 0.05f;

    /// <returns>Null when the scene is not part of this raid or the object is missing</returns>
    public static GameObject Find(SceneObject target, ManualLogSource logger)
    {
        var scene = SceneManager.GetSceneByName(target.Scene);
        if (!scene.isLoaded)
        {
            return null;
        }

        var position = new Vector3(target.Position[0], target.Position[1], target.Position[2]);
        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.name != target.Path[0])
            {
                continue;
            }

            if (target.Path.Length == 1)
            {
                return root;
            }

            var found = Find(root.transform, target.Path, 1, position);
            if (found != null)
            {
                return found.gameObject;
            }
        }

        logger.LogWarning($"{string.Join('/', target.Path)} at {position} is not in the scene {target.Scene}");
        return null;
    }

    private static Transform Find(Transform parent, string[] path, int depth, Vector3 position)
    {
        var isLast = depth == path.Length - 1;
        for (var i = 0; i < parent.childCount; i++)
        {
            var child = parent.GetChild(i);
            if ((isLast && Vector3.Distance(child.position, position) >= SamePlace) || child.name != path[depth])
            {
                continue;
            }

            var found = isLast ? child : Find(child, path, depth + 1, position);
            if (found != null)
            {
                return found;
            }
        }

        return null;
    }
}
