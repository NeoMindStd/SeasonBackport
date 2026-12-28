namespace EFT.AmmoEffectsSystem.Generated;

public sealed class NoHitBloodAmmoEffect : IAmmoEffect
{
    public EAmmoEffectId AmmoEffectId => EAmmoEffectId.NoHitBlood;

    public EAmmoEffectPhase Phases { get; set; }
}
