using UnityEngine;

namespace SPTushonka.SeasonBackport.Povodyr;

internal static class SceneObjects
{
    // Names repeat on the map, so the position decides between objects with the same path
    public static Transform Find(string path, Vector3 position)
    {
        var names = path.Split('/');
        var root = GameObject.Find($"/{names[0]}");
        return root == null ? null : FindClosest(root.transform, names, 1, position);
    }

    public static Vector3 ToVector(float[] values)
    {
        return new Vector3(values[0], values[1], values[2]);
    }

    private static Transform FindClosest(Transform parent, string[] names, int depth, Vector3 position)
    {
        if (depth == names.Length)
        {
            return parent;
        }

        Transform closest = null;
        for (var i = 0; i < parent.childCount; i++)
        {
            var child = parent.GetChild(i);
            if (child.name != names[depth])
            {
                continue;
            }

            var found = FindClosest(child, names, depth + 1, position);
            if (found != null && (closest == null || (found.position - position).sqrMagnitude < (closest.position - position).sqrMagnitude))
            {
                closest = found;
            }
        }

        return closest;
    }
}
