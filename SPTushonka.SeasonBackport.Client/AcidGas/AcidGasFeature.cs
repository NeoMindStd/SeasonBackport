using SPTushonka.SeasonBackport.AcidGas.Patches;

namespace SPTushonka.SeasonBackport.AcidGas;

internal static class AcidGasFeature
{
    public static void Enable()
    {
        AcidGasSettings.Watch();
        new AcidGasStartPatch().Enable();
        new ImageEffectsPatch().Enable();
        new HealthPanelPatch().Enable();
        new BodyPartPanelPatch().Enable();
    }
}
