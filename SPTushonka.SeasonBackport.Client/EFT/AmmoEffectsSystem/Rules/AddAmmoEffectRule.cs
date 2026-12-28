using System.Collections.Generic;

namespace EFT.AmmoEffectsSystem.Rules;

public sealed class AddAmmoEffectRule(List<IAmmoEffect> effects) : AmmoEffectRule
{
    private readonly List<IAmmoEffect> _effects = effects;

    public override void Apply(List<IAmmoEffect> effects)
    {
        foreach (var effect in _effects)
        {
            if (!Contains(effects, effect.AmmoEffectId))
            {
                effects.Add(effect);
            }
        }
    }

    private static bool Contains(List<IAmmoEffect> effects, EAmmoEffectId id)
    {
        foreach (var effect in effects)
        {
            if (effect.AmmoEffectId == id)
            {
                return true;
            }
        }

        return false;
    }
}
