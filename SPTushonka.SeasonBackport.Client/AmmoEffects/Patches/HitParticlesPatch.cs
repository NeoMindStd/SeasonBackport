using System.Reflection;
using HarmonyLib;
using Il2CppSystems.Effects;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

internal class HitParticlesPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Effects), nameof(Effects.AddEffectEmit));
    }

    [PatchPrefix]
    public static void Prefix(ref bool withDecal, ref float volume, ref bool isHitPointVisible)
    {
        if (HitEffectPatch.IsBloodless)
        {
            withDecal = false;
            isHitPointVisible = false;
        }

        if (HitEffectPatch.IsSilent)
        {
            volume = 0f;
        }
    }
}
