using System.Collections.Generic;

namespace EFT.AmmoEffectsSystem.Rules;

public abstract class AmmoEffectRule
{
    public abstract void Apply(List<IAmmoEffect> effects);
}
