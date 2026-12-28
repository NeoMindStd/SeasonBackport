namespace SPTushonka.SeasonBackport.Airdrops;

public static class AirdropsFeature
{
    public static void Enable()
    {
        SummonPolicy.Watch();
        new AirdropInitPatch().Enable();
        new AirdropCooldownPatch().Enable();
        new AirdropEventPatch().Enable();
        new AirdropFlarePatch().Enable();
        new AutoAirdropPatch().Enable();
    }
}
