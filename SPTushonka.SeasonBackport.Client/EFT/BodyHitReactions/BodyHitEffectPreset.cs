using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;

namespace EFT.BodyHitReactions;

public class BodyHitEffectPreset(IntPtr pointer) : ScriptableObject(pointer)
{
    // The bundle fills these fields
#pragma warning disable CS0649
    [Il2CppFieldName(nameof(_id))]
    private Il2CppValueField<int> _id;

    [Il2CppFieldName(nameof(_targetHit))]
    private Il2CppValueField<byte> _targetHit;

    [Il2CppFieldName(nameof(_bodyPlayMode))]
    private Il2CppValueField<int> _bodyPlayMode;

    [Il2CppFieldName(nameof(_vfxPrefab))]
    private Il2CppReferenceField<BodyHitEffectVfx> _vfxPrefab;

    [Il2CppFieldName(nameof(_sound))]
    private Il2CppReferenceField<SoundBank> _sound;

    [Il2CppFieldName(nameof(_ignoreWhilePlaying))]
    private Il2CppValueField<bool> _ignoreWhilePlaying;
#pragma warning restore CS0649

    [HideFromIl2Cpp]
    public EBodyHitReactionId Id
    {
        get { return (EBodyHitReactionId)_id.Value; }
    }

    [HideFromIl2Cpp]
    public EBodyHitReactionTrigger TargetHit
    {
        get { return (EBodyHitReactionTrigger)_targetHit.Value; }
    }

    [HideFromIl2Cpp]
    public EBodyHitEffectPlayMode BodyPlayMode
    {
        get { return (EBodyHitEffectPlayMode)_bodyPlayMode.Value; }
    }

    [HideFromIl2Cpp]
    public BodyHitEffectVfx VfxPrefab
    {
        get { return _vfxPrefab.Value; }
    }

    [HideFromIl2Cpp]
    public SoundBank Sound
    {
        get { return _sound.Value; }
    }

    [HideFromIl2Cpp]
    public bool IgnoreWhilePlaying
    {
        get { return _ignoreWhilePlaying.Value; }
    }
}
