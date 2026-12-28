using System;
using System.Collections.Generic;
using EFT.GameTriggers;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Povodyr.Hallucinations;

internal static class HallucinationBuilder
{
    public static void Build(Dictionary<string, HallucinationKind> kinds)
    {
        if (!ClassInjector.IsTypeRegisteredInIl2Cpp<HandlerHallucinationAnimatedObject>())
        {
            ClassInjector.RegisterTypeInIl2Cpp<HandlerHallucinationAnimatedObject>();
            ClassInjector.RegisterTypeInIl2Cpp<HandlerHallucinationEyes>();
            ClassInjector.RegisterTypeInIl2Cpp<HandlerHallucinationFlashlight>();
            ClassInjector.RegisterTypeInIl2Cpp<HandlerHallucinationLaser>();
            ClassInjector.RegisterTypeInIl2Cpp<HandlerHallucinationShadow>();
        }

        Add(kinds["Eyes"], holder => holder.AddComponent<HandlerHallucinationEyes>());
        Add(kinds["Flashlight"], holder => holder.AddComponent<HandlerHallucinationFlashlight>());
        Add(kinds["Laser"], holder => holder.AddComponent<HandlerHallucinationLaser>());
        Add(kinds["Shadow"], holder => holder.AddComponent<HandlerHallucinationShadow>());
    }

    private static void Add(HallucinationKind kind, Func<GameObject, HandlerHallucinationAnimatedObject> addHandler)
    {
        var positionX = CreateCurve(kind.PositionX);
        var positionY = CreateCurve(kind.PositionY);
        var positionZ = CreateCurve(kind.PositionZ);
        var rotationX = CreateCurve(kind.RotationX);
        var rotationY = CreateCurve(kind.RotationY);
        var rotationZ = CreateCurve(kind.RotationZ);
        foreach (var entry in kind.Objects)
        {
            var animated = SceneObjects.Find(entry.Path, SceneObjects.ToVector(entry.Position));
            if (animated == null)
            {
                continue;
            }

            // Awake reads the fields, so the object stays off until they are set
            var holder = new GameObject("HallucinationHandler");
            holder.SetActive(false);
            holder.transform.SetParent(animated.parent, false);
            var handler = addHandler(holder);
            handler._outerEnterTriggerId = entry.OuterEnter;
            handler._innerEnterTriggerId = entry.InnerEnter;
            handler._innerExitTriggerId = entry.InnerExit;
            handler._animatedObject = animated;
            handler._chance = kind.Chance;
            handler._duration = kind.Duration;
            handler._cooldown = kind.Cooldown;
            handler._trackPlayer = kind.TrackPlayer;
            handler._positionX = positionX;
            handler._positionY = positionY;
            handler._positionZ = positionZ;
            handler._rotationX = rotationX;
            handler._rotationY = rotationY;
            handler._rotationZ = rotationZ;
            if (handler is HandlerHallucinationShadow shadow)
            {
                shadow._lightSource = animated.parent.Find(entry.Light).gameObject;
            }

            holder.SetActive(true);
        }
    }

    private static AnimationCurve CreateCurve(float[][] keys)
    {
        var curve = new AnimationCurve();
        foreach (var key in keys)
        {
            curve.AddKey(new Keyframe(key[0], key[1], key[2], key[3]));
        }

        return curve;
    }
}
