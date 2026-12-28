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
    public static void PatchPrefix(JumpPlayerState __instance, float __0, out JumpValues __state)
    {
        __state = new JumpValues(__instance._liftForce, __instance._skilledBoost, __instance._stateTime);

        // The game adds gravity for the time since the lift delay, which is none when both are equal
        __instance._liftForce = GetAverageVelocity(__state, __instance._liftDelay, __0);
        __instance._skilledBoost = 1f;
        __instance._stateTime = __instance._liftDelay;
    }

    [PatchPostfix]
    public static void PatchPostfix(JumpPlayerState __instance, JumpValues __state)
    {
        __instance._liftForce = __state.LiftForce;
        __instance._skilledBoost = __state.SkilledBoost;
        __instance._stateTime = __state.StateTime;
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
