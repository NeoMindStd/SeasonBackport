namespace SPTushonka.SeasonBackport.Perks;

public static class PerksFeature
{
    public static void Enable()
    {
        PerkStats.Add();
        new PerkEffectReaderPatch().Enable();
    }
}
