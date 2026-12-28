namespace EFT.AmmoEffectsSystem.Generated;

public sealed class NoBodyReactionAmmoEffect : IAmmoEffect
{
    public EAmmoEffectId AmmoEffectId => EAmmoEffectId.NoBodyReaction;

    public EAmmoEffectPhase Phases { get; set; }
}
