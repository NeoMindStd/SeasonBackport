using System.Collections.Generic;

namespace EFT.AmmoEffectsSystem.Rules;

public sealed class SubjectRules(List<AmmoEffectRule> rules)
{
    public readonly List<AmmoEffectRule> Rules = rules;
    public readonly Dictionary<IReadOnlyList<IAmmoEffect>, IReadOnlyList<IAmmoEffect>> Resolved = [];

    public bool HasSameRules(List<AmmoEffectRule> rules)
    {
        if (Rules.Count != rules.Count)
        {
            return false;
        }

        for (var i = 0; i < rules.Count; i++)
        {
            if (Rules[i] != rules[i])
            {
                return false;
            }
        }

        return true;
    }
}
