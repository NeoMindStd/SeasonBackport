using System;

namespace EFT.BodyHitReactions;

[Flags]
public enum EBodyHitReactionTrigger : byte
{
    None = 0,
    Penetrated = 1,
    Blocked = 2,
    All = Penetrated | Blocked,
}
