using System.Collections.Generic;
using EFT.AmmoEffectsSystem.Generated;
using EFT.AmmoEffectsSystem.Handlers;

namespace EFT.AmmoEffectsSystem;

public sealed class AmmoEffectsRegistry
{
    public bool TryParseId(string name, out EAmmoEffectId id)
    {
        switch (name)
        {
            case "AimPunchReducer":
                id = EAmmoEffectId.AimPunchReducer;
                return true;
            case "ArmorDamageReducer":
                id = EAmmoEffectId.ArmorDamageReducer;
                return true;
            case "BodyDamageReducer":
                id = EAmmoEffectId.BodyDamageReducer;
                return true;
            case "NoBodyHitEffects":
                id = EAmmoEffectId.NoBodyHitEffects;
                return true;
            case "NoBodyReaction":
                id = EAmmoEffectId.NoBodyReaction;
                return true;
            case "NoHitBlood":
                id = EAmmoEffectId.NoHitBlood;
                return true;
            case "NoHitSound":
                id = EAmmoEffectId.NoHitSound;
                return true;
            case "Orexigenic":
                id = EAmmoEffectId.Orexigenic;
                return true;
            default:
                id = default;
                return false;
        }
    }

    public IAmmoEffect CreateEffect(EAmmoEffectId id)
    {
        return id switch
        {
            EAmmoEffectId.AimPunchReducer => new AimPunchReducerAmmoEffect(),
            EAmmoEffectId.ArmorDamageReducer => new ArmorDamageReducerAmmoEffect(),
            EAmmoEffectId.BodyDamageReducer => new BodyDamageReducerAmmoEffect(),
            EAmmoEffectId.NoBodyHitEffects => new NoBodyHitEffectsAmmoEffect(),
            EAmmoEffectId.NoBodyReaction => new NoBodyReactionAmmoEffect(),
            EAmmoEffectId.NoHitBlood => new NoHitBloodAmmoEffect(),
            EAmmoEffectId.NoHitSound => new NoHitSoundAmmoEffect(),
            EAmmoEffectId.Orexigenic => new OrexigenicAmmoEffect(),
            _ => null,
        };
    }

    public Dictionary<EAmmoEffectId, AmmoEffectHandler> CreateHandlers()
    {
        return new Dictionary<EAmmoEffectId, AmmoEffectHandler>
        {
            { EAmmoEffectId.AimPunchReducer, new AimPunchReducerHandler() },
            { EAmmoEffectId.ArmorDamageReducer, new ArmorDamageReducerHandler() },
            { EAmmoEffectId.BodyDamageReducer, new BodyDamageReducerHandler() },
            { EAmmoEffectId.NoBodyHitEffects, new NoBodyHitEffectsHandler() },
            { EAmmoEffectId.NoBodyReaction, new NoBodyReactionHandler() },
            { EAmmoEffectId.NoHitBlood, new NoHitBloodHandler() },
            { EAmmoEffectId.NoHitSound, new NoHitSoundHandler() },
            { EAmmoEffectId.Orexigenic, new OrexigenicHandler() },
        };
    }
}
