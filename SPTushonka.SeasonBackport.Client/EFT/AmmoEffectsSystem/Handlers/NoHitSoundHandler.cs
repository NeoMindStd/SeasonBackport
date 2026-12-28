using EFT.AmmoEffectsSystem.Generated;
using EFT.Ballistics;
using SPTushonka.SeasonBackport.AmmoEffects;

namespace EFT.AmmoEffectsSystem.Handlers;

public sealed class NoHitSoundHandler : AmmoEffectHandler<NoHitSoundAmmoEffect>
{
    protected override void OnHit(ref AmmoDamageInfo damageInfo, NoHitSoundAmmoEffect effect)
    {
        damageInfo.SuppressedFeedback |= EHitFeedbackSuppress.HitSound;
    }

    protected override void OnEnd(ref AmmoDamageInfo damageInfo, NoHitSoundAmmoEffect effect)
    {
        damageInfo.SuppressedFeedback |= EHitFeedbackSuppress.HitSound;
    }
}
