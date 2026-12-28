namespace SPTushonka.SeasonBackport.HideoutStash;

public static class HideoutStashFeature
{
    public static void Enable()
    {
        new AreaStashSpawnPatch().Enable();
        new CircleStashSpawnPatch().Enable();
    }
}
