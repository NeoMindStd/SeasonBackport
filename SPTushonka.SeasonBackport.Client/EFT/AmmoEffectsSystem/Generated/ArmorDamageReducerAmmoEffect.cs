namespace EFT.AmmoEffectsSystem.Generated;

public sealed class ArmorDamageReducerAmmoEffect : IAmmoEffect
{
    public EAmmoEffectId AmmoEffectId => EAmmoEffectId.ArmorDamageReducer;

    public EAmmoEffectPhase Phases { get; set; }

    public float Multiplier { get; set; }
}
