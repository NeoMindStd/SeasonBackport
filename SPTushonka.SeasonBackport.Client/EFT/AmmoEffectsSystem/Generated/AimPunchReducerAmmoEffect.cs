namespace EFT.AmmoEffectsSystem.Generated;

public sealed class AimPunchReducerAmmoEffect : IAmmoEffect
{
    public EAmmoEffectId AmmoEffectId => EAmmoEffectId.AimPunchReducer;

    public EAmmoEffectPhase Phases { get; set; }

    public float ReduceMultiplier { get; set; }
}
