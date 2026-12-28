namespace SPTushonka.SeasonBackport.Interactives;

public static class InteractivesFeature
{
    public static void Enable()
    {
        new StartStatePatch().Enable();
        new LocationScenePatch().Enable();
    }
}
