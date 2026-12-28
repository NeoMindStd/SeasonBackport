namespace EFT.AmmoEffectsSystem.Generated;

public sealed class BodyDamageReducerAmmoEffect : IAmmoEffect
{
    public EAmmoEffectId AmmoEffectId => EAmmoEffectId.BodyDamageReducer;

    public EAmmoEffectPhase Phases { get; set; }

    public float Multiplier { get; set; }
}
