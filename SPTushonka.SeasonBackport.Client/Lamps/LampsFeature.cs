namespace SPTushonka.SeasonBackport.Lamps;

public static class LampsFeature
{
    public static void Enable()
    {
        new LampInitializePatch().Enable();
        new LampIntensityPatch().Enable();
        new LampSwitchPatch().Enable();
        new LampRaidEndPatch().Enable();
        new CullingLightAwakePatch().Enable();
        new CullingLightVisibilityPatch().Enable();
        new CullingLightUpdatePatch().Enable();
        new CullingLightDisablePatch().Enable();
    }
}
