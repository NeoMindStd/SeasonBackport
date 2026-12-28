using EFT.AmmoEffectsSystem.Generated;
using EFT.Ballistics;
using SPTushonka.SeasonBackport.AmmoEffects;

namespace EFT.AmmoEffectsSystem.Handlers;

public sealed class NoBodyReactionHandler : AmmoEffectHandler<NoBodyReactionAmmoEffect>
{
    protected override void OnHit(ref AmmoDamageInfo damageInfo, NoBodyReactionAmmoEffect effect)
    {
        damageInfo.SuppressedFeedback |= EHitFeedbackSuppress.BodyReaction;
    }

    protected override void OnEnd(ref AmmoDamageInfo damageInfo, NoBodyReactionAmmoEffect effect)
    {
        damageInfo.SuppressedFeedback |= EHitFeedbackSuppress.BodyReaction;
    }
}
