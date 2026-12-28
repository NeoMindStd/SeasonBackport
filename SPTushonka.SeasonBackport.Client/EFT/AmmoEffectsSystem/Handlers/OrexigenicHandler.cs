using EFT.AmmoEffectsSystem.Generated;
using SPTushonka.SeasonBackport.AmmoEffects;

namespace EFT.AmmoEffectsSystem.Handlers;

public sealed class OrexigenicHandler : AmmoEffectHandler<OrexigenicAmmoEffect>
{
    protected override void OnEnd(ref AmmoDamageInfo damageInfo, OrexigenicAmmoEffect effect)
    {
        damageInfo.EnergyDamage = effect.Value;
    }
}
