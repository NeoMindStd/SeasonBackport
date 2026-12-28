using System.Collections.Generic;
using System.Reflection;
using System.Text.Json;
using EFT;
using EFT.Interactive;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using JsonType;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Transits;

internal static class TransitsFeature
{
    private const int TriggersLayer = 13;

    private static Dictionary<int, TransitPlace> _places;

    public static void Enable()
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream("Transits.transits.json");
        _places = [];
        foreach (var place in JsonSerializer.Deserialize<List<TransitPlace>>(stream, JsonSerializerOptions.Web))
        {
            _places.Add(place.Id, place);
        }

        new TransitPointsPatch().Enable();
    }

    public static void AddMissing(TransitController controller, Il2CppReferenceArray<LocationSettings.Location.TransitParameters> transits)
    {
        if (transits == null)
        {
            return;
        }

        foreach (var transit in transits)
        {
            if (transit.active && !controller.pointsById.ContainsKey(transit.id) && _places.TryGetValue(transit.id, out var place))
            {
                Add(controller, transit, place);
            }
        }
    }

    private static void Add(TransitController controller, LocationSettings.Location.TransitParameters transit, TransitPlace place)
    {
        // The point starts to work as soon as its object is active, so it gets its settings first
        var holder = new GameObject(place.Name) { layer = TriggersLayer };
        holder.SetActive(false);
        holder.transform.SetPositionAndRotation(
            ToVector(place.Position),
            new Quaternion(place.Rotation[0], place.Rotation[1], place.Rotation[2], place.Rotation[3])
        );

        var box = holder.AddComponent<BoxCollider>();
        box.isTrigger = true;
        box.size = ToVector(place.Size);
        box.center = ToVector(place.Center);

        var point = holder.AddComponent<TransitPoint>();
        point.parameters = transit;
        point.Controller = controller;
        point.Requirements = new Il2CppSystem.Collections.Generic.List<TransitRequirement>();
        controller.TryInitRequirementReferences(point);
        TransitController.TryInitCompletedQuestRequirement(point);
        controller.pointsById.Add(transit.id, point);
        holder.SetActive(true);
    }

    private static Vector3 ToVector(float[] values)
    {
        return new Vector3(values[0], values[1], values[2]);
    }
}
