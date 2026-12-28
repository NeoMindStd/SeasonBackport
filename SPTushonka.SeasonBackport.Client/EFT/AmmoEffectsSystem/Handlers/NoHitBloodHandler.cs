using EFT.AmmoEffectsSystem.Generated;
using EFT.Ballistics;
using SPTushonka.SeasonBackport.AmmoEffects;

namespace EFT.AmmoEffectsSystem.Handlers;

public sealed class NoHitBloodHandler : AmmoEffectHandler<NoHitBloodAmmoEffect>
{
    protected override void OnHit(ref AmmoDamageInfo damageInfo, NoHitBloodAmmoEffect effect)
    {
        damageInfo.SuppressedFeedback |= EHitFeedbackSuppress.HitBlood;
    }

    protected override void OnEnd(ref AmmoDamageInfo damageInfo, NoHitBloodAmmoEffect effect)
    {
        damageInfo.SuppressedFeedback |= EHitFeedbackSuppress.HitBlood;
    }
}
