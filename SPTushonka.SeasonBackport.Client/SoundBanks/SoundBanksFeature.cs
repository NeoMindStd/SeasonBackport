namespace SPTushonka.SeasonBackport.SoundBanks;

public static class SoundBanksFeature
{
    public static void Enable()
    {
        new SoundBankLoadPatch().Enable();
        new SoundBankUnloadPatch().Enable();
    }
}
