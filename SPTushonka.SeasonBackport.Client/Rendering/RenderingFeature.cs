using BepInEx.Logging;
using SPTushonka.SeasonBackport.Rendering.Patches;
using SPTushonka.SeasonBackport.Screens.Prefabs;

namespace SPTushonka.SeasonBackport.Rendering;

internal static class RenderingFeature
{
    public static void Enable(ManualLogSource log)
    {
        new RenderProfilePatch().Enable();
        new ThermalVisionActivatedPatch().Enable();
        new ThermalVisionDeactivatedPatch().Enable();
        new LightBeamsPatch().Enable();

        var shaders = new PrefabBundle("render14", log);
        if (!shaders.Exists)
        {
            log.LogError("The bundle render14 is missing, fog and wet ground keep the look of 1.3.5");
            return;
        }

        RenderProfile.Shaders = shaders;
        new FogTargetsPatch().Enable();
        new FogEndPatch().Enable();
        new SkyLightPatch().Enable();
        new DaySkyLightPatch().Enable();
        new ReflectionsPatch().Enable();
        new RoofEdgesPatch().Enable();
        new WetGroundPatch().Enable();
        new ScopeLensPatch().Enable();
        new ScopeLensEndPatch().Enable();
        new OpticGlassPatch().Enable();
        new ScopeGlassPatch().Enable();
        new DecorLensPatch().Enable();
        new LaserPatch().Enable();
        new CollimatorEnabledPatch().Enable();
        new CollimatorDisabledPatch().Enable();
        new CollimatorUpdatedPatch().Enable();
        new DecalsCreatedPatch().Enable();
        new DecalsUpdatePatch().Enable();
        new DecalsEndPatch().Enable();
        new DecalsCameraPatch().Enable();
        new DecalsRenderPatch().Enable();
        new DecalsInvalidatePatch().Enable();
        new DecalsCameraEndPatch().Enable();
        new OldDecalsStartPatch().Enable();
        new OldDecalsImpactPatch().Enable();
        new OldDecalsEnvironmentBloodPatch().Enable();
        new OldDecalsBleedingPatch().Enable();
        new OldDecalsClearPatch().Enable();
    }
}
