namespace SPTushonka.SeasonBackport.MagazineLoading;

public static class MagazineLoadingFeature
{
    public static void Enable()
    {
        new LoadStartCountPatch().Enable();
        new LoadRingPatch().Enable();
        new UnloadRingPatch().Enable();
    }
}
