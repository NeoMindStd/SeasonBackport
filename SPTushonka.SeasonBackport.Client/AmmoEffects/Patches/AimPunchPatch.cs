using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

internal class AimPunchPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ForceEffector), nameof(ForceEffector.AddForce), [typeof(float), typeof(float), typeof(float)]);
    }

    [PatchPrefix]
    public static bool Prefix(ref float strength)
    {
        strength *= 1f - CurrentHit.Info.AimPunchReduction;
        return CurrentHit.Info.AimPunchReduction < 1f;
    }
}
