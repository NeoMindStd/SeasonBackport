using System.Reflection;
using EFT;
using EFT.Ballistics;
using Fika.Core.Main.Players;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.AmmoEffects;
using SPTushonka.SeasonBackport.BodyHitReactions;

namespace SPTushonka.SeasonBackport.Fika.HitReactions;

// Observed players skip Player.ApplyDamageInfo
internal class ObservedHitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.ShotReactions));
    }

    [PatchPostfix]
    public static void Postfix(Player __instance, DamageInfo shot)
    {
        if (__instance is ObservedPlayer && __instance.HealthController.IsAlive)
        {
            HitReactionsRaid.Current?.Notify(__instance, shot, shot.BodyPartColliderType, CurrentHit.Info.SuppressedFeedback);
        }
    }
}
