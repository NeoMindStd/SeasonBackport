using System;
using System.Reflection;
using EFT;
using EFT.Ballistics;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

internal class HitSoundPatch(Type controller) : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            controller,
            nameof(EffectsController.OnPlayerDamaged),
            [typeof(float), typeof(EBodyPart), typeof(EDamageType), typeof(float), typeof(MaterialType)]
        );
    }

    [PatchPrefix]
    public static void Prefix(ref MaterialType special)
    {
        if (CurrentHit.IsSuppressed(EHitFeedbackSuppress.HitSound))
        {
            special = MaterialType.None;
        }
    }
}
