using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using EFT.Interactive;
using UnityEngine;

namespace SPTushonka.SeasonBackport.QuestZones;

internal static class QuestZonesFeature
{
    private static Dictionary<string, List<QuestZone>> _zones;

    public static void Enable()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("QuestZones.zones.json");
        _zones = JsonSerializer.Deserialize<Dictionary<string, List<QuestZone>>>(stream, JsonSerializerOptions.Web);
        new QuestZonesPatch().Enable();
    }

    public static void Create(string location)
    {
        // Both level ranges of Ground Zero use the same scenes
        var map = location == "Sandbox_high" ? "Sandbox" : location;
        if (!_zones.TryGetValue(map, out var zones))
        {
            return;
        }

        foreach (var zone in zones)
        {
            Create(zone);
        }
    }

    private static void Create(QuestZone zone)
    {
        var holder = new GameObject(zone.Id);
        holder.transform.SetPositionAndRotation(
            ToVector(zone.Position),
            new Quaternion(zone.Rotation[0], zone.Rotation[1], zone.Rotation[2], zone.Rotation[3])
        );

        var box = holder.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = ToVector(zone.Size);
        box.center = ToVector(zone.Center);

        if (zone.Kind == "visit")
        {
            holder.AddComponent<ExperienceTrigger>().SetId(zone.Id);
            return;
        }

        var place = holder.AddComponent<PlaceItemTrigger>();
        place.SetId(zone.Id);
        place._canSetInHandsForQuickUse = true;
    }

    private static Vector3 ToVector(float[] values)
    {
        return new Vector3(values[0], values[1], values[2]);
    }
}
