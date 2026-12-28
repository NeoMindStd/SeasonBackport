using System.Collections.Generic;

namespace EFT.AmmoEffectsSystem.Rules;

public sealed class RemoveAmmoEffectRule(HashSet<EAmmoEffectId> effectIds) : AmmoEffectRule
{
    private readonly HashSet<EAmmoEffectId> _effectIds = effectIds;

    public override void Apply(List<IAmmoEffect> effects)
    {
        for (var i = effects.Count - 1; i >= 0; i--)
        {
            if (_effectIds.Contains(effects[i].AmmoEffectId))
            {
                effects.RemoveAt(i);
            }
        }
    }
}
