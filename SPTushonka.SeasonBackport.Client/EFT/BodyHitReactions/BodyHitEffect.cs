using System;
using System.Collections.Generic;
using EFT.Ballistics;
using EFT.EnvironmentEffect;
using Il2CppInterop.Runtime.Attributes;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.SeasonBackport.BodyHitReactions;
using UnityEngine;

namespace EFT.BodyHitReactions;

public sealed class BodyHitEffect(IntPtr pointer) : BodyHitReaction(pointer)
{
    private readonly List<ParticleSystem> _particleSystems = [];
    private readonly List<ParticleSystem> _boundParticleSystems = [];
    private readonly List<KeyValuePair<EBodyPart, ParticleSystem>> _bindings = [];
    private BodyHitEffectPreset _preset;
    private BodyHitEffectVfx _vfx;

    [HideFromIl2Cpp]
    public override EBodyHitReactionId Id
    {
        get { return _preset == null ? default : _preset.Id; }
    }

    [HideFromIl2Cpp]
    public override EBodyHitReactionTrigger TargetHit
    {
        get { return _preset == null ? EBodyHitReactionTrigger.None : _preset.TargetHit; }
    }

    [HideFromIl2Cpp]
    public void Setup(BodyHitEffectPreset preset)
    {
        _preset = preset;
    }

    [HideFromIl2Cpp]
    public override void Init(PlayerBody playerBody)
    {
        DestroyVfx();
        var prefab = _preset == null ? null : _preset.VfxPrefab;
        if (prefab == null)
        {
            return;
        }

        _vfx = Instantiate(prefab, transform);
        foreach (var system in _vfx.GetComponentsInChildren<ParticleSystem>(true))
        {
            _particleSystems.Add(system);
        }

        if (_preset.BodyPlayMode == EBodyHitEffectPlayMode.AllBodyParts && playerBody.PlayerBones != null)
        {
            BindAll(playerBody.PlayerBones.BodyPartColliders);
        }

        StopAll();
    }

    [HideFromIl2Cpp]
    public override void OnDeath()
    {
        StopAll();
    }

    [HideFromIl2Cpp]
    protected override void OnHit(in BodyHitContext context)
    {
        if ((context.SuppressedFeedback & EHitFeedbackSuppress.BodyHitEffects) != 0)
        {
            return;
        }

        if (_preset != null && _preset.IgnoreWhilePlaying && IsPlaying())
        {
            return;
        }

        PlaySound(context.HitCollider == null ? transform.position : context.HitPoint);
        if (_vfx == null)
        {
            return;
        }

        PlayImpact(context.HitPoint, context.HitNormal);
        if (_preset.BodyPlayMode == EBodyHitEffectPlayMode.AllBodyParts)
        {
            PlayAll();
            return;
        }

        var systems = context.HitCollider == null ? null : _vfx.GetParticleSystems(context.BodyPart);
        if (systems == null)
        {
            return;
        }

        foreach (var system in systems)
        {
            if (system != null && Attach(system, context.HitCollider))
            {
                Restart(system);
            }
        }
    }

    private static void Restart(ParticleSystem system)
    {
        system.Stop(false, ParticleSystemStopBehavior.StopEmitting);
        system.Play(false);
    }

    private static bool Attach(ParticleSystem system, Collider collider)
    {
        ParticleShape shape = new(system);
        Vector3 center;
        var box = collider.TryCast<BoxCollider>();
        if (box != null)
        {
            center = box.center;
            shape.SetType(ParticleSystemShapeType.Box);
            shape.SetScale(box.size);
        }
        else
        {
            var sphere = collider.TryCast<SphereCollider>();
            if (sphere != null)
            {
                center = sphere.center;
                shape.SetType(ParticleSystemShapeType.Sphere);
                shape.SetRadius(sphere.radius);
                shape.SetScale(Vector3.one);
            }
            else
            {
                var capsule = collider.TryCast<CapsuleCollider>();
                if (capsule == null)
                {
                    return false;
                }

                center = capsule.center;
                var diameter = capsule.radius * 2f;
                var scale = Vector3.one;
                scale[capsule.direction] = diameter <= 0f ? 1f : Mathf.Max(1f, capsule.height / diameter);
                shape.SetType(ParticleSystemShapeType.Sphere);
                shape.SetRadius(capsule.radius);
                shape.SetScale(scale);
            }
        }

        shape.SetPosition(Vector3.zero);
        shape.SetRotation(Vector3.zero);
        var systemTransform = system.transform;
        var parent = collider.transform;
        if (systemTransform.parent != parent)
        {
            systemTransform.SetParent(parent, false);
        }

        systemTransform.localPosition = center;
        systemTransform.localRotation = Quaternion.identity;
        systemTransform.localScale = Vector3.one;
        return true;
    }

    [HideFromIl2Cpp]
    private void BindAll(Il2CppReferenceArray<BodyPartCollider> bodyPartColliders)
    {
        if (bodyPartColliders == null)
        {
            return;
        }

        _vfx.CollectBindings(_bindings);
        foreach (var (bodyPart, template) in _bindings)
        {
            foreach (var bodyPartCollider in bodyPartColliders)
            {
                if (bodyPartCollider == null || bodyPartCollider.BodyPartType != bodyPart || bodyPartCollider.Collider == null)
                {
                    continue;
                }

                var system = Instantiate(template, transform);
                _particleSystems.Add(system);
                if (Attach(system, bodyPartCollider.Collider))
                {
                    _boundParticleSystems.Add(system);
                }
            }
        }

        _bindings.Clear();
    }

    private void PlaySound(Vector3 position)
    {
        var sound = _preset == null ? null : _preset.Sound;
        if (sound == null || !MonoBehaviourSingleton<BetterAudio>.Exist(out var audio))
        {
            return;
        }

        var environmentManager = EnvironmentManager.Instance;
        var environment = environmentManager == null ? EnvironmentType.Outdoor : environmentManager.GetEnvironmentByPos(position);
        new SpatialAudioBuilder(audio, sound)
            .At(position)
            .WithEnvironment(environment)
            .WithOcclusion(true, EOcclusionTest.OneShotPropagation)
            .RequiresUpdate(false)
            .Start();
    }

    private void PlayImpact(Vector3 position, Vector3 normal)
    {
        var impact = _vfx.Impact;
        if (impact == null)
        {
            return;
        }

        var rotation = normal.sqrMagnitude > 0f ? Quaternion.LookRotation(normal) : Quaternion.identity;
        impact.transform.SetPositionAndRotation(position, rotation);
        impact.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
        impact.Play(false);
    }

    private void PlayAll()
    {
        foreach (var system in _boundParticleSystems)
        {
            if (system != null)
            {
                Restart(system);
            }
        }
    }

    private bool IsPlaying()
    {
        foreach (var system in _particleSystems)
        {
            if (system != null && system.particleCount > 0)
            {
                return true;
            }
        }

        return false;
    }

    private void StopAll()
    {
        foreach (var system in _particleSystems)
        {
            if (system != null)
            {
                system.Stop(false, ParticleSystemStopBehavior.StopEmittingAndClear);
            }
        }
    }

    private void DestroyVfx()
    {
        foreach (var system in _particleSystems)
        {
            if (system != null && (_vfx == null || system.gameObject != _vfx.gameObject))
            {
                Destroy(system.gameObject);
            }
        }

        _particleSystems.Clear();
        _boundParticleSystems.Clear();
        if (_vfx != null)
        {
            Destroy(_vfx.gameObject);
        }

        _vfx = null;
    }

    private void OnDestroy()
    {
        DestroyVfx();
    }
}
