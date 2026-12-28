namespace SPTushonka.SeasonBackport.Perks;

public static class PerksFeature
{
    public static void Enable()
    {
        new PerkEffectReaderPatch().Enable();
    }
}
