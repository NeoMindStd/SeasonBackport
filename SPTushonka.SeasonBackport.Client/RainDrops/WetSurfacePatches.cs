using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.RainDrops;

public class WetSurfaceEnablePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(RainCondensator), nameof(RainCondensator.OnEnable));
    }

    [PatchPostfix]
    public static void PatchPostfix(RainCondensator __instance)
    {
        if (__instance.enabled)
        {
            WetSurfaces.Add(__instance);
        }
    }
}

public class WetSurfaceDisablePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(RainCondensator), nameof(RainCondensator.OnDisable));
    }

    [PatchPrefix]
    public static void PatchPrefix(RainCondensator __instance)
    {
        WetSurfaces.Remove(__instance);
    }
}

public class WetSurfaceUpdatePatch : ModulePatch
{
    // The per frame loop of RainCondensatorController is inlined into the effects of the raid camera
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(RainCondensator), nameof(RainCondensator.UpdateValues));
    }

    // The game writes to the first material slots, also when the wet material sits in a later one
    [PatchPrefix]
    public static bool PatchPrefix(RainCondensator __instance)
    {
        return !WetSurfaces.TryUpdate(__instance);
    }
}
