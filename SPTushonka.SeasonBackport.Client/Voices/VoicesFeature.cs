using SPTushonka.SeasonBackport.Voices.Patches;

namespace SPTushonka.SeasonBackport.Voices;

public static class VoicesFeature
{
    public static void Enable()
    {
        new SpeakerInitPatch().Enable();
        new SpeakerReplaceVoicePatch().Enable();
    }
}
