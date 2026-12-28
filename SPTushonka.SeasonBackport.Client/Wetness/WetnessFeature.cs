using SPTushonka.SeasonBackport.Wetness.Patches;

namespace SPTushonka.SeasonBackport.Wetness;

public static class WetnessFeature
{
    public static void Enable()
    {
        new SetWettingPatch().Enable();
        new PrecipitationDisposePatch().Enable();
        new SurfaceSnowPatch().Enable();
    }
}
