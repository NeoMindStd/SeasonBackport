using SPTushonka.SeasonBackport.Inertia.Patches;

namespace SPTushonka.SeasonBackport.Inertia;

public static class InertiaFeature
{
    public static void Enable()
    {
        new IdleMotionPatch().Enable();
        new SprintToIdleMotionPatch().Enable();
    }
}
