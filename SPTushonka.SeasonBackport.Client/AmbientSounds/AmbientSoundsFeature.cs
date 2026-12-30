using SPTushonka.SeasonBackport.AmbientSounds.Patches;

namespace SPTushonka.SeasonBackport.AmbientSounds;

public static class AmbientSoundsFeature
{
    public static void Enable()
    {
        new RandomPointEventsPatch().Enable();
        new RandomClipFinishedPatch().Enable();
        new RandomClipRestoredPatch().Enable();
        new ReverbVolumePatch().Enable();
        new ReverbClipPatch().Enable();
    }
}
