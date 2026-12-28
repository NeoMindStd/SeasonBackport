namespace SPTushonka.SeasonBackport.Bushes;

public static class BushesFeature
{
    public static void Enable()
    {
        new BushEnterPatch().Enable();
        new BushExitPatch().Enable();
        new BushRaidEndPatch().Enable();
        new SilentPlantsPatch().Enable();
    }
}
