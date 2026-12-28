using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace EFT.AmmoEffectsSystem.Rules;

[JsonConverter(typeof(AmmoEffectsRulesConfigConverter))]
public sealed class AmmoEffectsRulesConfig
{
    public List<AmmoEffectRuleConfig> World = [];
    public Dictionary<EPlayerSide, List<AmmoEffectRuleConfig>> Sides = [];
    public Dictionary<WildSpawnType, List<AmmoEffectRuleConfig>> Roles = [];
    public Dictionary<string, List<AmmoEffectRuleConfig>> Players = [];
}
