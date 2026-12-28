namespace SPTushonka.SeasonBackport.ExitCars;

public static class ExitCarsFeature
{
    public static void Enable()
    {
        new ExitCarStartPatch().Enable();
        new ExitCarStatusPatch().Enable();
        new ExitCarDeparturePatch().Enable();
    }
}
