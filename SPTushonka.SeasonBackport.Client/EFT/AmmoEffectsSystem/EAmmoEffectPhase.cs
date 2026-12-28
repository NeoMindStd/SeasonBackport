using System;

namespace EFT.AmmoEffectsSystem;

[Flags]
public enum EAmmoEffectPhase
{
    None = 0,
    Start = 1,
    End = 2,
    Hit = 4,
}
