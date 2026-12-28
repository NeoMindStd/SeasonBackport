using BepInEx.Logging;
using SPTushonka.SeasonBackport.Screens.Prefabs;

namespace SPTushonka.SeasonBackport.Grass;

public static class GrassFeature
{
    public static void Enable(ManualLogSource log)
    {
        new GrassTramplePatch().Enable();

        GrassWaves.Bundle = new PrefabBundle("grass14", log);
        if (!GrassWaves.Bundle.Exists)
        {
            log.LogError("The bundle grass14 is missing, the waves in the grass keep the look of 1.3.5");
            return;
        }

        new GrassShaderPatch().Enable();
        new GrassWavePatch().Enable();
        new GrassWaveEndPatch().Enable();
    }
}
