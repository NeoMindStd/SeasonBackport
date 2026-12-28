using System.Reflection;
using EFT.Ballistics;
using HarmonyLib;
using Il2CppSystems.Effects;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

internal class BodyBloodPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EffectsCommutator), nameof(EffectsCommutator.PlayerMeshesHit));
    }

    [PatchPrefix]
    public static bool Prefix()
    {
        return !CurrentHit.IsSuppressed(EHitFeedbackSuppress.HitBlood);
    }
}
