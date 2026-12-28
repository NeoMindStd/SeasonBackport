using System.Reflection;
using EFT.Animations;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.FrameRate.Patches;

public class WeaponEffectorsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ProceduralWeaponAnimation), nameof(ProceduralWeaponAnimation.ProcessEffectors));
    }

    [PatchPrefix]
    public static void PatchPrefix(ProceduralWeaponAnimation __instance, ref float __0, ref int __1, Vector3 __2, Vector3 __3)
    {
        if (__1 <= 0)
        {
            return;
        }

        var motion = __instance.MotionReact;
        motion.Motion = __2;
        motion.Velocity = __3;
        __instance._strategy.ProcessEffectors(__instance, __0, __1);

        // Every game creates its players with EUpdateQueue.Update, so the arms move by the frame time
        __0 = Time.deltaTime;
        __1 = 0;
    }
}
