using System.Collections.Generic;
using EFT.Interactive;

namespace SPTushonka.SeasonBackport.Interactives;

internal static class UnlockedObjects
{
    private static readonly Dictionary<string, List<string>> _scenesById = Load();

    public static bool Contains(WorldInteractiveObject target)
    {
        // Some ids exist in several maps
        return target.Id != null && _scenesById.TryGetValue(target.Id, out var scenes) && scenes.Contains(target.gameObject.scene.name);
    }

    private static Dictionary<string, List<string>> Load()
    {
        Dictionary<string, List<string>> scenesById = [];
        foreach (var (scene, ids) in InteractivesData.Load<string[]>("UnlockedObjects"))
        {
            foreach (var id in ids)
            {
                if (!scenesById.TryGetValue(id, out var scenes))
                {
                    scenesById[id] = scenes = [];
                }

                scenes.Add(scene);
            }
        }

        return scenesById;
    }
}
