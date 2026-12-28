using EFT.Quests;
using JsonType;
using SPTushonka.SeasonBackport.Json;

namespace SPTushonka.SeasonBackport.Gps;

internal static class GpsData
{
    private const string SignalField = "GpsAvailable";
    private const string DefaultExitField = "GpsDefaultExit";
    private const string QuestPointsField = "gpsPoints";

    public static void Watch()
    {
        ExtraFields.Watch<LocationSettings.Location>(SignalField);
        ExtraFields.Watch<BackendExitTriggerSettings>(DefaultExitField);
        ExtraFields.Watch<QuestTemplate>(QuestPointsField);
    }

    public static bool HasSignal(LocationSettings.Location location)
    {
        return ExtraFields.Read<bool>(location, SignalField);
    }

    public static bool IsDefaultExit(LocationSettings.Location location, string exitName)
    {
        foreach (var exit in location.exits)
        {
            if (exit.Name == exitName && ExtraFields.Read<bool>(exit, DefaultExitField))
            {
                return true;
            }
        }

        return false;
    }

    public static GpsQuestPointInfo[] GetQuestPoints(Quest quest)
    {
        return ExtraFields.Read<GpsQuestPointInfo[]>(quest.Template, QuestPointsField) ?? [];
    }
}

/// <param name="LocationId">Database id of the map</param>
public sealed record GpsQuestPointInfo(string Id, string LocationId, string Name, string Description, GpsCoordinates Coordinates);

public sealed record GpsCoordinates(float X, float Z);
