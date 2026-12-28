using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.Ballistics;
using HarmonyLib;
using Il2CppSystems.Effects;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmmoEffects.Patches;

internal class BodyReactionPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.ShotReactions));
    }

    [PatchPrefix]
    public static bool Prefix(Player __instance, DamageInfo shot)
    {
        if (!CurrentHit.IsSuppressed(EHitFeedbackSuppress.BodyReaction))
        {
            return true;
        }

        if (!CurrentHit.IsSuppressed(EHitFeedbackSuppress.HitBlood) && Singleton<Effects>.Instantiated)
        {
            var renderers = __instance._preAllocatedRenderersList;
            renderers.Clear();
            __instance._playerBody.GetBodyRenderersNonAlloc(renderers);
            Singleton<Effects>.Instance.EffectsCommutator.PlayerMeshesHit(renderers, shot.HitPoint, -shot.HitNormal);
        }

        return false;
    }
}
