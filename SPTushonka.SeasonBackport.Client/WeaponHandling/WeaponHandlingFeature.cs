using SPTushonka.SeasonBackport.WeaponHandling.Patches;

namespace SPTushonka.SeasonBackport.WeaponHandling;

public static class WeaponHandlingFeature
{
    public static void Enable()
    {
        new ToggleBipodPatch().Enable();
        new FirstLoadedCamoraPatch().Enable();
        new LoadedCamoraCasesPatch().Enable();
        new MenuFireModePatch().Enable();
    }
}
