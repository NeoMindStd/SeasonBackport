using BepInEx.Logging;
using SPTushonka.SeasonBackport.ChangedScenes.Patches;

namespace SPTushonka.SeasonBackport.ChangedScenes;

internal static class ChangedScenesFeature
{
    public static ManualLogSource Log { get; private set; }

    public static void Enable(ManualLogSource logger)
    {
        Log = logger;
        ContainerSounds.FindActiveMaps(logger);

        new SceneObjectsPatch().Enable();
        new TraderRoomPatch().Enable();
        new ContainerSoundsPatch().Enable();
        new ExitZoneHintPatch().Enable();
        new VoiceSourcePatch().Enable();
    }
}
