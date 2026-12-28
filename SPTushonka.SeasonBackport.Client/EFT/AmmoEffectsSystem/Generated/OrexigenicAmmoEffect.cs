namespace EFT.AmmoEffectsSystem.Generated;

public sealed class OrexigenicAmmoEffect : IAmmoEffect
{
    public EAmmoEffectId AmmoEffectId => EAmmoEffectId.Orexigenic;

    public EAmmoEffectPhase Phases { get; set; }

    public float Value { get; set; }
}
