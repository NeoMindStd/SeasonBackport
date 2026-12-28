using System.Collections.Generic;
using System.Text.Json;

namespace EFT.AmmoEffectsSystem.Rules;

public sealed class AmmoEffectRuleConfig
{
    public EAmmoEffectRuleOperation Operation;
    public List<string> EffectIds = [];
    public JsonElement Effects;
    public string Comment;
}
