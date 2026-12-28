namespace EFT.AmmoEffectsSystem;

public interface IAmmoEffect
{
    EAmmoEffectId AmmoEffectId { get; }
    EAmmoEffectPhase Phases { get; set; }
}
