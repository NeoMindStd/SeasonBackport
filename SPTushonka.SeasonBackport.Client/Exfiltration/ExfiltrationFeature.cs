namespace SPTushonka.SeasonBackport.Exfiltration;

public static class ExfiltrationFeature
{
    public static void Enable()
    {
        ScavExitSettings.Watch();
        new ScavExitsPatch().Enable();
    }
}
