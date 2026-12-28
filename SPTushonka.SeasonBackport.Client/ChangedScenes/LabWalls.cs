using UnityEngine;
using UnityEngine.SceneManagement;

namespace SPTushonka.SeasonBackport.ChangedScenes;

internal static class LabWalls
{
    private const string TestRoomScene = "Laboratory_Research_Test_Room";
    private const string Walls = "BLOCKERS";
    private const string GlassWall = "BLOCKERZ_FAKEWALL (9)";

    private static readonly Vector3 _leftPosition = new(-136.1397f, 1.8853f, -351.34f);
    private static readonly Vector3 _leftScale = new(8.478285f, 4.092309f, 0.4f);
    private static readonly Vector3 _rightPosition = new(-125.5828f, 1.8788f, -351.34f);
    private static readonly Vector3 _rightScale = new(8.331017f, 4.105229f, 0.4f);

    public static void Widen()
    {
        var scene = SceneManager.GetSceneByName(TestRoomScene);
        if (!scene.isLoaded)
        {
            return;
        }

        foreach (var root in scene.GetRootGameObjects())
        {
            if (root.name != Walls)
            {
                continue;
            }

            for (var i = 0; i < root.transform.childCount; i++)
            {
                var wall = root.transform.GetChild(i);
                if (wall.name != GlassWall)
                {
                    continue;
                }

                var isLeft = wall.localPosition.x < -130f;
                wall.localPosition = isLeft ? _leftPosition : _rightPosition;
                wall.localScale = isLeft ? _leftScale : _rightScale;
            }
        }
    }
}
