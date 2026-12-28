using BepInEx.Logging;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using SPTushonka.SeasonBackport.SoundMixer.Patches;

namespace SPTushonka.SeasonBackport.SoundMixer;

internal static class SoundMixerFeature
{
    public static void Enable(ManualLogSource logger)
    {
        if (MixerData.Replace(new PrefabBundle("mixer14", logger), logger))
        {
            new HearingControllerPatch().Enable();
            new HearingResetPatch().Enable();
            new HearingApplyPatch().Enable();
        }
    }
}
