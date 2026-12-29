using System.Reflection;
using EFT.Ballistics;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AdjacentHits;

internal class ShotWarmUpPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BallisticCalculatorPrewarmer), nameof(BallisticCalculatorPrewarmer.SimulateShot));
    }

    // This shot always fails in Shot.Init. Running it through FragmentCreatePatch would log an error in every raid
    [PatchPrefix]
    public static bool Prefix(ref Shot __result)
    {
        __result = null;
        return false;
    }
}
