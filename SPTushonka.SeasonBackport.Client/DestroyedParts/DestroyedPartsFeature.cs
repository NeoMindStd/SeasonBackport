using SPTushonka.SeasonBackport.DestroyedParts.Patches;

namespace SPTushonka.SeasonBackport.DestroyedParts;

public static class DestroyedPartsFeature
{
    public static void Enable()
    {
        new ApplyDamagePatch().Enable();
        new TryToKillAfterDestroyPartPatch().Enable();
    }
}
