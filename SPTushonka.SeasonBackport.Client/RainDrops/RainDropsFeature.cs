namespace SPTushonka.SeasonBackport.RainDrops;

public static class RainDropsFeature
{
    public static void Enable()
    {
        new WetSurfaceEnablePatch().Enable();
        new WetSurfaceDisablePatch().Enable();
        new WetSurfaceUpdatePatch().Enable();
    }
}
