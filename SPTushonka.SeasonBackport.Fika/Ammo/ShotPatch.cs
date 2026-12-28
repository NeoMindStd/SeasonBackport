using System;
using System.Reflection;
using EFT;
using EFT.Ballistics;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.AmmoEffects;
using SPTushonka.SeasonBackport.AmmoEffects.Patches;

namespace SPTushonka.SeasonBackport.Fika.Ammo;

// Fika overrides Player.ApplyShot without a call to the original
internal class ShotPatch(Type player) : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(player, nameof(Player.ApplyShot));
    }

    [PatchPrefix]
    public static void Prefix(DamageInfo damageInfo, out AmmoDamageInfo __state)
    {
        ApplyShotPatch.Prefix(damageInfo, out __state);
    }

    [PatchFinalizer]
    public static void Finalizer(AmmoDamageInfo __state)
    {
        ApplyShotPatch.Finalizer(__state);
    }
}
