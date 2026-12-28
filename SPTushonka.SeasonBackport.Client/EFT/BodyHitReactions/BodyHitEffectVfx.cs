using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using Il2CppInterop.Runtime.InteropTypes.Fields;
using UnityEngine;

namespace EFT.BodyHitReactions;

public class BodyHitEffectVfx(IntPtr pointer) : MonoBehaviour(pointer)
{
    // The bundle fills these fields
#pragma warning disable CS0649
    [Il2CppFieldName(nameof(_impact))]
    private Il2CppReferenceField<ParticleSystem> _impact;

    [Il2CppFieldName(nameof(_parts))]
    private Il2CppReferenceField<Il2CppReferenceArray<BodyHitEffectVfxPart>> _parts;
#pragma warning restore CS0649

    [HideFromIl2Cpp]
    public ParticleSystem Impact
    {
        get { return _impact.Value; }
    }

    [HideFromIl2Cpp]
    public Il2CppReferenceArray<ParticleSystem> GetParticleSystems(EBodyPart bodyPart)
    {
        foreach (var part in _parts.Value)
        {
            if (part.BodyPart == bodyPart)
            {
                return part.ParticleSystems;
            }
        }

        return null;
    }

    [HideFromIl2Cpp]
    public void CollectBindings(List<KeyValuePair<EBodyPart, ParticleSystem>> bindings)
    {
        bindings.Clear();
        foreach (var part in _parts.Value)
        {
            var bodyPart = part.BodyPart;
            foreach (var system in part.ParticleSystems)
            {
                if (system != null)
                {
                    bindings.Add(new KeyValuePair<EBodyPart, ParticleSystem>(bodyPart, system));
                }
            }
        }
    }
}
