using System;
using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.FrameRate.Patches;

public class JumpMotionlessPatch : ModulePatch
{
    private const float MotionlessSpeed = 0.006f;
    private const int MaxMotionlessFrames = 5;
    private const int MaxMotionlessFramesOfGame = 3;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(JumpPlayerState), nameof(JumpPlayerState.ManualAnimatorMoveUpdate));
    }

    [PatchPrefix]
    public static void PatchPrefix(JumpPlayerState __instance, float __0)
    {
        if (__instance._jumpState != JumpPlayerState.EJumpState.Jump || !__instance._hasLastHeight)
        {
            return;
        }

        var height = __instance.MovementContext.TransformPosition.y;
        if (Math.Abs(height - __instance._lastPlayerHeight) >= __0 * MotionlessSpeed)
        {
            __instance._framesWithoutMotion = 0;
            __instance._hasLastHeight = false;
            return;
        }

        if (__instance._framesWithoutMotion < MaxMotionlessFrames)
        {
            __instance._framesWithoutMotion++;
            __instance.FreefallTime = __0;
            __instance._hasLastHeight = false;
            return;
        }

        // The game's own check runs next and ends the jump above this count
        __instance._framesWithoutMotion = MaxMotionlessFramesOfGame;
        __instance._lastPlayerHeight = height;
    }
}
