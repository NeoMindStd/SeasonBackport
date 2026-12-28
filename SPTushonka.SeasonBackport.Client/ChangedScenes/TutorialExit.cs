using BepInEx.Logging;
using EFT.GameTriggers;
using SPTushonka.SeasonBackport.Seasons;

namespace SPTushonka.SeasonBackport.ChangedScenes;

internal static class TutorialExit
{
    private static readonly SceneObject _exit = new("Sandbox_SL_Design_Main", ["Tutorial_Triggers", "05_Exit"], [50.99f, 23.931f, -66.85f]);

    public static void Change(ManualLogSource logger)
    {
        var exit = SceneSearch.Find(_exit, logger);
        if (exit == null)
        {
            return;
        }

        var enter = exit.GetComponent<TriggerZone>();
        enter._mode = TriggerZone.ETriggerZoneMode.Enter;

        // The slash closes the hint
        var leave = exit.AddComponent<TriggerZone>();
        leave._mode = TriggerZone.ETriggerZoneMode.Exit;
        leave._triggerId = $"/{enter._triggerId}";
        leave._botPolitic = enter._botPolitic;
        leave._specificBots = enter._specificBots;
    }
}
