using System.Reflection;
using EFT;
using EFT.Ballistics;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

public class ApplyShotPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.ApplyShot));
    }

    [PatchPrefix]
    public static void Prefix(DamageInfo damageInfo, out AmmoDamageInfo __state)
    {
        __state = CurrentHit.Info;
        CurrentHit.BeginDamage(damageInfo.SourceId, damageInfo.Player);
        if (CurrentHit.Info.BodyDamageReduction > 0f)
        {
            damageInfo.Damage *= 1f - CurrentHit.Info.BodyDamageReduction;
        }
    }

    [PatchFinalizer]
    public static void Finalizer(AmmoDamageInfo __state)
    {
        CurrentHit.Info = __state;
    }
}
