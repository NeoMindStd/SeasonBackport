using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Rendering.Patches;

public class LaserPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LaserBeam), nameof(LaserBeam.Awake));
    }

    [PatchPrefix]
    public static void PatchPrefix(LaserBeam __instance)
    {
        RenderProfile.ChangeLaser(__instance.BeamMaterial);
        RenderProfile.ChangeLaser(__instance.PointMaterial);
    }
}
