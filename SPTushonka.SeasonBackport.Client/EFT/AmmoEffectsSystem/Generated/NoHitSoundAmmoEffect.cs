namespace EFT.AmmoEffectsSystem.Generated;

public sealed class NoHitSoundAmmoEffect : IAmmoEffect
{
    public EAmmoEffectId AmmoEffectId => EAmmoEffectId.NoHitSound;

    public EAmmoEffectPhase Phases { get; set; }
}
