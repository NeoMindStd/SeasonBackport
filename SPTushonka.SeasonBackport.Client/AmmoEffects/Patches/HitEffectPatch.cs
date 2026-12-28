using System.Reflection;
using EFT.Ballistics;
using HarmonyLib;
using Il2CppSystems.Effects;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

internal class HitEffectPatch : ModulePatch
{
    internal static bool IsBloodless { get; private set; }

    internal static bool IsSilent { get; private set; }

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EffectsCommutator), nameof(EffectsCommutator.PlayHitEffect));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        IsBloodless = CurrentHit.IsSuppressed(EHitFeedbackSuppress.HitBlood);
        IsSilent = CurrentHit.IsSuppressed(EHitFeedbackSuppress.HitSound);
        return !IsBloodless || !IsSilent;
    }

    [PatchFinalizer]
    public static void Finalizer()
    {
        IsBloodless = false;
        IsSilent = false;
    }
}
