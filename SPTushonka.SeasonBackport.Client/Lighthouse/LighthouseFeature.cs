namespace SPTushonka.SeasonBackport.Lighthouse;

public static class LighthouseFeature
{
    public static void Enable()
    {
        new DroppedCutscenePatch().Enable();
        new ZoneReconnectPatch().Enable();
        new ZoneExitPatch().Enable();
        new ZoneDestroyPatch().Enable();
    }
}
