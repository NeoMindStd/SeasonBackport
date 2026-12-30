using System.Reflection;
using EFT;
using EFT.Ballistics;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.AmmoEffects;

namespace SPTushonka.SeasonBackport.BodyHitReactions.Patches;

public class BodyHitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.ApplyDamageInfo));
    }

    [PatchPrefix]
    private static void PatchPrefix(Player __instance, DamageInfo damageInfo, EBodyPartColliderType colliderType)
    {
        var health = __instance.ActiveHealthController;
        if (health != null && health.IsAlive)
        {
            HitReactionsRaid.Current?.Notify(__instance, damageInfo, colliderType, CurrentHit.Info.SuppressedFeedback);
        }
    }
}
