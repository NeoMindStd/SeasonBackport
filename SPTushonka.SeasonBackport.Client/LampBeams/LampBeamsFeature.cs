using BepInEx.Unity.IL2CPP;

namespace SPTushonka.SeasonBackport.LampBeams;

public static class LampBeamsFeature
{
    public static void Enable(BasePlugin plugin)
    {
        plugin.AddComponent<LampBeamWatcher>();
        new FlickerAwakePatch().Enable();
    }
}
