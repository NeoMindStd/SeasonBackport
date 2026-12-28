using EFT;
using JsonType;
using SPTushonka.SeasonBackport.Json;

namespace SPTushonka.SeasonBackport.Povodyr;

internal static class PovodyrSettings
{
    private const string FieldName = "BossPovadyrReleaseSettings";

    public static void Watch()
    {
        ExtraFields.Watch<LocationSettings.Location.BotLocationEvents>(FieldName);
    }

    public static BossPovadyrReleaseSettings Read()
    {
        if (!TarkovApplication.Exist(out var application))
        {
            return null;
        }

        var events = application.CurrentRaidSettings.SelectedLocation.Events;
        return events == null ? null : ExtraFields.Read<BossPovadyrReleaseSettings>(events, FieldName)?.Clamp();
    }
}
