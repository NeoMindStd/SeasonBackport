using System;

namespace EFT.Ballistics;

[Flags]
public enum EHitFeedbackSuppress : byte
{
    None = 0,
    BodyReaction = 1,
    HitSound = 2,
    HitBlood = 4,
    BodyHitEffects = 8,
}
