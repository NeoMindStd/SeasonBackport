using EFT.Ballistics;
using UnityEngine;

namespace EFT.BodyHitReactions;

public readonly struct BodyHitContext
{
    public readonly Vector3 HitPoint;
    public readonly Vector3 HitNormal;
    public readonly Collider HitCollider;
    public readonly EBodyPartColliderType ColliderType;
    public readonly EBodyPart BodyPart;
    public readonly float Damage;
    public readonly bool Penetrated;
    public readonly int AggressorRaidId;
    public readonly bool IsAuthoritative;
    public readonly EHitFeedbackSuppress SuppressedFeedback;

    /// <summary>
    ///     Describes a hit
    /// </summary>
    /// <param name="damageInfo">Damage of the hit</param>
    /// <param name="colliderType">Collider that was hit</param>
    /// <param name="playerBones">Bones of the player who was hit</param>
    /// <param name="isAuthoritative">Whether this client applies the damage</param>
    /// <param name="suppressedFeedback">Feedback the ammo switches off, a field of the damage in 1.4</param>
    public BodyHitContext(
        DamageInfo damageInfo,
        EBodyPartColliderType colliderType,
        PlayerBones playerBones,
        bool isAuthoritative,
        EHitFeedbackSuppress suppressedFeedback
    )
    {
        var bodyPart = Find(colliderType, playerBones);
        var collider = bodyPart == null ? null : bodyPart.Collider;
        HitPoint = damageInfo.HitPoint;
        HitNormal = damageInfo.HitNormal;
        HitCollider = collider == null ? damageInfo.HitCollider : collider;
        ColliderType = colliderType;
        BodyPart = bodyPart == null ? EBodyPart.Common : bodyPart.BodyPartType;
        Damage = damageInfo.Damage;
        Penetrated = !damageInfo.DeflectedBy.HasValue && !damageInfo.BlockedBy.HasValue;
        AggressorRaidId = damageInfo.Player?.iPlayer?.RaidId ?? 0;
        IsAuthoritative = isAuthoritative;
        SuppressedFeedback = suppressedFeedback;
    }

    /// <summary>
    ///     Describes a reaction that starts without a hit
    /// </summary>
    /// <param name="colliderType">Collider the reaction starts at</param>
    /// <param name="playerBones">Bones of the player</param>
    /// <param name="damage">Damage to report</param>
    /// <param name="penetrated">Whether the reaction counts as a penetration</param>
    /// <param name="isAuthoritative">Whether this client decides about the reaction</param>
    public BodyHitContext(EBodyPartColliderType colliderType, PlayerBones playerBones, float damage, bool penetrated, bool isAuthoritative)
    {
        var bodyPart = Find(colliderType, playerBones);
        var collider = bodyPart == null ? null : bodyPart.Collider;
        HitPoint = collider == null ? Vector3.zero : collider.bounds.center;
        HitNormal = collider == null ? Vector3.up : collider.transform.forward;
        HitCollider = collider;
        ColliderType = colliderType;
        BodyPart = bodyPart == null ? EBodyPart.Common : bodyPart.BodyPartType;
        Damage = damage;
        Penetrated = penetrated;
        IsAuthoritative = isAuthoritative;
    }

    private static BodyPartCollider Find(EBodyPartColliderType colliderType, PlayerBones playerBones)
    {
        if (colliderType == EBodyPartColliderType.None || playerBones == null)
        {
            return null;
        }

        return playerBones.BodyPartCollidersDictionary.TryGetValue(colliderType, out var bodyPart) ? bodyPart : null;
    }
}
