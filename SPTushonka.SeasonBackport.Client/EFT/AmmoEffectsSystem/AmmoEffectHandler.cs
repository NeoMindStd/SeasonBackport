using SPTushonka.SeasonBackport.AmmoEffects;

namespace EFT.AmmoEffectsSystem;

public abstract class AmmoEffectHandler
{
    public abstract void HandleHit(ref AmmoDamageInfo damageInfo, IAmmoEffect effect);

    public abstract void HandleEnd(ref AmmoDamageInfo damageInfo, IAmmoEffect effect);
}

public abstract class AmmoEffectHandler<TEffect> : AmmoEffectHandler
    where TEffect : class, IAmmoEffect
{
    public override void HandleHit(ref AmmoDamageInfo damageInfo, IAmmoEffect effect)
    {
        if (effect is TEffect ownEffect)
        {
            OnHit(ref damageInfo, ownEffect);
        }
    }

    public override void HandleEnd(ref AmmoDamageInfo damageInfo, IAmmoEffect effect)
    {
        if (effect is TEffect ownEffect)
        {
            OnEnd(ref damageInfo, ownEffect);
        }
    }

    protected virtual void OnHit(ref AmmoDamageInfo damageInfo, TEffect effect) { }

    protected virtual void OnEnd(ref AmmoDamageInfo damageInfo, TEffect effect) { }
}
