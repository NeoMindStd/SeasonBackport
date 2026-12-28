using SPTushonka.SeasonBackport.AnimationEvents.Patches;

namespace SPTushonka.SeasonBackport.AnimationEvents;

public static class AnimationEventsFeature
{
    public static void Enable()
    {
        new AnimatorEventHandlerPatch().Enable();
        new StreamingAnimatorsPatch().Enable();
    }
}
