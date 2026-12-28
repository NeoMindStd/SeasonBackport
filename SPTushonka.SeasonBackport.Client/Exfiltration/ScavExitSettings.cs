using CommonAssets.Scripts.Game;
using EFT;
using EFT.Interactive;
using JsonType;
using SPTushonka.SeasonBackport.Json;

namespace SPTushonka.SeasonBackport.Exfiltration;

internal static class ScavExitSettings
{
    private const string FieldName = "scavExits";

    public static void Watch()
    {
        ExtraFields.Watch<LocationSettings.Location>(FieldName);
    }

    public static BackendScavExitTriggerSettings[] Read()
    {
        // The hideout sets up its exits without a selected location
        var location = TarkovApplication.Exist(out var application) ? application.CurrentRaidSettings.SelectedLocation : null;
        return location == null ? null : ExtraFields.Read<BackendScavExitTriggerSettings[]>(location, FieldName);
    }

    public static void Apply(ExfiltrationController controller, BackendScavExitTriggerSettings[] settings)
    {
        var exits = controller._optionalExitsBuffer;
        for (var i = exits.Count - 1; i >= 0; i--)
        {
            var exit = exits[i];
            if (exit.TryCast<SharedExfiltrationPoint>() != null)
            {
                continue;
            }

            var found = Find(settings, exit.Settings.Name);
            if (found != null)
            {
                exit.Settings.ExfiltrationTime = found.ExfiltrationTime;
                continue;
            }

            exits.RemoveAt(i);
            exit.SetStatusLogged(EExfiltrationStatus.NotPresent, "ApplyScavExitSettings");
        }
    }

    private static BackendScavExitTriggerSettings Find(BackendScavExitTriggerSettings[] settings, string name)
    {
        if (string.IsNullOrEmpty(name))
        {
            return null;
        }

        foreach (var exit in settings)
        {
            if (exit.Name == name)
            {
                return exit;
            }
        }

        return null;
    }
}
