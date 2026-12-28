using SPTushonka.SeasonBackport.BotSounds.Patches;

namespace SPTushonka.SeasonBackport.BotSounds;

public static class BotSoundsFeature
{
    public static void Enable()
    {
        new ItemSoundVolumePatch().Enable();
        new ShouldSayPatch().Enable();
    }
}
