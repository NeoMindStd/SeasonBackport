using System.Reflection;
using HarmonyLib;
using Il2CppSystems.Effects;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

internal class EnvironmentBloodPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EffectsCommutator), nameof(EffectsCommutator.CheckEnvironmentHitAfterBodyHit));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return !HitEffectPatch.IsBloodless;
    }
}
