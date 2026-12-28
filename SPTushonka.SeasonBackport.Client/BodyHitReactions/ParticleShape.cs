using System;
using Il2CppInterop.Runtime;
using UnityEngine;

namespace SPTushonka.SeasonBackport.BodyHitReactions;

/// <summary>
///     Changes where a particle system emits. This client has no <c>ParticleSystem.shape</c>, only the engine calls behind it
/// </summary>
internal readonly struct ParticleShape(ParticleSystem system)
{
    private const string Module = "UnityEngine.ParticleSystem/ShapeModule::";

    private static readonly SetInt TypeCall = IL2CPP.ResolveICall<SetInt>(Module + "set_shapeType");
    private static readonly SetFloat RadiusCall = IL2CPP.ResolveICall<SetFloat>(Module + "set_radius");
    private static readonly SetVector PositionCall = IL2CPP.ResolveICall<SetVector>(Module + "set_position_Injected");
    private static readonly SetVector RotationCall = IL2CPP.ResolveICall<SetVector>(Module + "set_rotation_Injected");
    private static readonly SetVector ScaleCall = IL2CPP.ResolveICall<SetVector>(Module + "set_scale_Injected");

    private delegate void SetInt(ref IntPtr module, int value);

    private delegate void SetFloat(ref IntPtr module, float value);

    private delegate void SetVector(ref IntPtr module, ref Vector3 value);

    public void SetType(ParticleSystemShapeType type)
    {
        var module = system.Pointer;
        TypeCall(ref module, (int)type);
    }

    public void SetRadius(float radius)
    {
        var module = system.Pointer;
        RadiusCall(ref module, radius);
    }

    public void SetPosition(Vector3 position)
    {
        var module = system.Pointer;
        PositionCall(ref module, ref position);
    }

    public void SetRotation(Vector3 rotation)
    {
        var module = system.Pointer;
        RotationCall(ref module, ref rotation);
    }

    public void SetScale(Vector3 scale)
    {
        var module = system.Pointer;
        ScaleCall(ref module, ref scale);
    }
}
