using SPTushonka.SeasonBackport.Btr.Patches;

namespace SPTushonka.SeasonBackport.Btr;

public static class BtrFeature
{
    public static void Enable()
    {
        new BtrStartPatch().Enable();
        new BtrUpdatePatch().Enable();
        new BtrWheelsDataPatch().Enable();
        new BtrDestroyPatch().Enable();
    }
}
