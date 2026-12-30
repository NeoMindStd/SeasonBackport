using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.FrameRate.Patches;

public class JumpMovementPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(JumpPlayerState), nameof(JumpPlayerState.ProcessJumpMovement));
    }

    [PatchPrefix]
    public static void PatchPrefix(JumpPlayerState __instance, float __0, out JumpValues? __state)
    {
        var jump = new JumpValues(__instance._liftForce, __instance._skilledBoost, __instance._stateTime);
        __state = jump;

        // The game adds gravity for the time since the lift delay, which is none when both are equal
        __instance._liftForce = GetAverageVelocity(jump, __instance._liftDelay, __0);
        __instance._skilledBoost = 1f;
        __instance._stateTime = __instance._liftDelay;
    }

    [PatchFinalizer]
    public static void PatchFinalizer(JumpPlayerState __instance, JumpValues? __state)
    {
        if (__state == null)
        {
            return;
        }

        var jump = __state.Value;
        __instance._liftForce = jump.LiftForce;
        __instance._skilledBoost = jump.SkilledBoost;
        __instance._stateTime = jump.StateTime;
    }

    private static Vector3 GetAverageVelocity(JumpValues jump, float liftDelay, float deltaTime)
    {
        var time = jump.StateTime - liftDelay;
        if (time <= 0f || deltaTime <= 0f)
        {
            return Vector3.zero;
        }

        var previousTime = Math.Max(0f, time - deltaTime);
        var lift = jump.LiftForce * jump.SkilledBoost * (time - previousTime);
        var fall = Physics.gravity * ((time * time - previousTime * previousTime) * 0.5f);
        return (lift + fall) / deltaTime;
    }
}
