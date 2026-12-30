using System;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;

namespace EFT.BodyHitReactions;

public abstract class BodyHitReaction(IntPtr pointer) : MonoBehaviour(pointer)
{
    [HideFromIl2Cpp]
    public bool ForceOnly { get; set; }

    [HideFromIl2Cpp]
    public abstract EBodyHitReactionId Id { get; }

    [HideFromIl2Cpp]
    public abstract EBodyHitReactionTrigger TargetHit { get; }

    [HideFromIl2Cpp]
    public abstract void Init(PlayerBody playerBody);

    [HideFromIl2Cpp]
    public void Handle(in BodyHitContext context)
    {
        var trigger = context.Penetrated ? EBodyHitReactionTrigger.Penetrated : EBodyHitReactionTrigger.Blocked;
        if (!ForceOnly && (TargetHit & trigger) != 0)
        {
            OnHit(context);
        }
    }

    [HideFromIl2Cpp]
    public void ForceHandle(in BodyHitContext context)
    {
        OnForceHit(context);
    }

    [HideFromIl2Cpp]
    public virtual void OnDeath() { }

    [HideFromIl2Cpp]
    protected abstract void OnHit(in BodyHitContext context);

    [HideFromIl2Cpp]
    protected virtual void OnForceHit(in BodyHitContext context)
    {
        OnHit(context);
    }
}
