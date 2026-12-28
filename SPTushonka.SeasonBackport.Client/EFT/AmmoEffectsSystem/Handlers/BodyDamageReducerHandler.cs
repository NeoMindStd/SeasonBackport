using EFT.AmmoEffectsSystem.Generated;
using SPTushonka.SeasonBackport.AmmoEffects;
using UnityEngine;

namespace EFT.AmmoEffectsSystem.Handlers;

public sealed class BodyDamageReducerHandler : AmmoEffectHandler<BodyDamageReducerAmmoEffect>
{
    protected override void OnHit(ref AmmoDamageInfo damageInfo, BodyDamageReducerAmmoEffect effect)
    {
        Apply(ref damageInfo, effect);
    }

    protected override void OnEnd(ref AmmoDamageInfo damageInfo, BodyDamageReducerAmmoEffect effect)
    {
        Apply(ref damageInfo, effect);
    }

    private static void Apply(ref AmmoDamageInfo damageInfo, BodyDamageReducerAmmoEffect effect)
    {
        damageInfo.BodyDamageReduction = 1f - Mathf.Clamp01(effect.Multiplier);
    }
}
