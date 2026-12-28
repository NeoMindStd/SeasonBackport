using System;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;

namespace EFT.BodyHitReactions;

public class BodyHitEffectVfxPart(IntPtr pointer) : Il2CppSystem.Object(pointer)
{
    // The bundle fills these fields
#pragma warning disable CS0649
    [Il2CppFieldName(nameof(_bodyPart))]
    private Il2CppValueField<EBodyPart> _bodyPart;

    [Il2CppFieldName(nameof(_particleSystems))]
    private Il2CppReferenceField<Il2CppReferenceArray<ParticleSystem>> _particleSystems;
#pragma warning restore CS0649

    [HideFromIl2Cpp]
    public EBodyPart BodyPart
    {
        get { return _bodyPart.Value; }
    }

    [HideFromIl2Cpp]
    public Il2CppReferenceArray<ParticleSystem> ParticleSystems
    {
        get { return _particleSystems.Value; }
    }
}
