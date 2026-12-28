using BepInEx.Logging;
using SPTushonka.SeasonBackport.Winter.Patches;

namespace SPTushonka.SeasonBackport.Winter;

internal static class WinterFeature
{
    public static ManualLogSource Log { get; private set; }

    public static void Enable(ManualLogSource log)
    {
        Log = log;
        new RenderStackInitializePatch().Enable();
        new SeasonStartPatch().Enable();
        new GroundMaterialPatch().Enable();
        new SnowTargetsPatch().Enable();
        new RaidEndPatch().Enable();
        new DecorationsPatch().Enable();
    }
}
