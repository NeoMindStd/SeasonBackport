using EFT.AmmoEffectsSystem.Generated;
using SPTushonka.SeasonBackport.AmmoEffects;
using UnityEngine;

namespace EFT.AmmoEffectsSystem.Handlers;

public sealed class ArmorDamageReducerHandler : AmmoEffectHandler<ArmorDamageReducerAmmoEffect>
{
    protected override void OnHit(ref AmmoDamageInfo damageInfo, ArmorDamageReducerAmmoEffect effect)
    {
        Apply(ref damageInfo, effect);
    }

    protected override void OnEnd(ref AmmoDamageInfo damageInfo, ArmorDamageReducerAmmoEffect effect)
    {
        Apply(ref damageInfo, effect);
    }

    private static void Apply(ref AmmoDamageInfo damageInfo, ArmorDamageReducerAmmoEffect effect)
    {
        damageInfo.ArmorDamageReduction = 1f - Mathf.Clamp01(effect.Multiplier);
    }
}
