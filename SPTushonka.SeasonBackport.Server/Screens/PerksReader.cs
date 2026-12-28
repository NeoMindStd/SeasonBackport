using System.Text.Json;
using System.Text.Json.Nodes;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Models.Eft.Seasons;
using SPTarkov.Server.Core.Utils;
using SPTushonka.SeasonBackport.Server.Database;

namespace SPTushonka.SeasonBackport.Server.Screens;

[Injectable(InjectionType.Singleton)]
public sealed class PerksReader(ModDatabase database)
{
    private const string AimingEffect = "aiming_sub_effects";
    private const string SubEffects = "subEffects";

    public SeasonalPerksResponse Load()
    {
        var json = database.Load<JsonObject>("season/perks.json");
        // The server's model needs seven sub effects, the aiming perks only have three
        var aiming = new Dictionary<string, object>();
        foreach (var perk in json["personal"]!.AsArray())
        {
            foreach (var effect in perk!["effects"]!.AsArray())
            {
                if ((string?)effect!["effectId"] == AimingEffect && effect.AsObject().Remove(SubEffects, out var subEffects))
                {
                    aiming.Add((string)perk["id"]!, subEffects!);
                }
            }
        }

        var perks = json.Deserialize<SeasonalPerksResponse>(JsonUtil.JsonSerializerOptionsNoIndent)!;
        foreach (var perk in perks.Personal)
        {
            if (aiming.TryGetValue(perk.Id, out var subEffects))
            {
                var effect = perk.Effects.Find(effect => effect.EffectId == AimingEffect)!;
                ExtraFields.AddMissing(effect, new Dictionary<string, object> { [SubEffects] = subEffects });
            }
        }

        return perks;
    }
}
