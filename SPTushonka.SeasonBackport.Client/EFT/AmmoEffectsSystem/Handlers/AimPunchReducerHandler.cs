using EFT.AmmoEffectsSystem.Generated;
using SPTushonka.SeasonBackport.AmmoEffects;
using UnityEngine;

namespace EFT.AmmoEffectsSystem.Handlers;

public sealed class AimPunchReducerHandler : AmmoEffectHandler<AimPunchReducerAmmoEffect>
{
    protected override void OnHit(ref AmmoDamageInfo damageInfo, AimPunchReducerAmmoEffect effect)
    {
        Apply(ref damageInfo, effect);
    }

    protected override void OnEnd(ref AmmoDamageInfo damageInfo, AimPunchReducerAmmoEffect effect)
    {
        Apply(ref damageInfo, effect);
    }

    private static void Apply(ref AmmoDamageInfo damageInfo, AimPunchReducerAmmoEffect effect)
    {
        damageInfo.AimPunchReduction = 1f - Mathf.Clamp01(effect.ReduceMultiplier);
    }
}
