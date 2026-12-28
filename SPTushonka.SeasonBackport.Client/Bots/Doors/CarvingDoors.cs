using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;

namespace SPTushonka.SeasonBackport.Bots.Doors;

internal static class CarvingDoors
{
    private static readonly Dictionary<string, HashSet<string>> _doorIdsByScene = Load();

    public static bool Contains(NavMeshDoorLink link)
    {
        return _doorIdsByScene.TryGetValue(link.gameObject.scene.name, out var doorIds) && doorIds.Contains(link.DoorId);
    }

    private static Dictionary<string, HashSet<string>> Load()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Bots.carving_doors.json");
        return JsonSerializer.Deserialize<Dictionary<string, HashSet<string>>>(stream);
    }
}
