using EFT.AmmoEffectsSystem.Generated;
using EFT.Ballistics;
using SPTushonka.SeasonBackport.AmmoEffects;

namespace EFT.AmmoEffectsSystem.Handlers;

public sealed class NoBodyHitEffectsHandler : AmmoEffectHandler<NoBodyHitEffectsAmmoEffect>
{
    protected override void OnHit(ref AmmoDamageInfo damageInfo, NoBodyHitEffectsAmmoEffect effect)
    {
        damageInfo.SuppressedFeedback |= EHitFeedbackSuppress.BodyHitEffects;
    }

    protected override void OnEnd(ref AmmoDamageInfo damageInfo, NoBodyHitEffectsAmmoEffect effect)
    {
        damageInfo.SuppressedFeedback |= EHitFeedbackSuppress.BodyHitEffects;
    }
}
