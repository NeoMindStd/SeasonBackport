namespace SPTushonka.SeasonBackport.AdjacentHits;

public static class AdjacentHitsFeature
{
    public static void Enable()
    {
        new FragmentCreatePatch().Enable();
        new FragmentCollisionPatch().Enable();
        new ShotWarmUpPatch().Enable();
    }
}
