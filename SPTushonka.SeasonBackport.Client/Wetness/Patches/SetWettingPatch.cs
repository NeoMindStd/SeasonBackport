using System;
using System.Reflection;
using EFT.CameraControl;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Wetness.Patches;

public class SetWettingPatch : ModulePatch
{
    private const float SecondsToGetWet = 60f;
    private const float SecondsToDry = 180f;

    private static IntPtr _controller;
    private static float _accumulatedWetting;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PrecipitationController), nameof(PrecipitationController.SetWetting));
    }

    [PatchPrefix]
    public static bool PatchPrefix(PrecipitationController __instance, float __0, float __1, Vector2 __2, float __3)
    {
        var effects = CameraManager.Exist ? CameraManager.Instance.EffectsController : null;
        if (effects == null)
        {
            return false;
        }

        var wetting = _controller == __instance.Pointer ? _accumulatedWetting : __0;
        _controller = __instance.Pointer;
        _accumulatedWetting = Mathf.Clamp01(wetting + GetChange(__0, __1, __2, __3));
        effects.WettingController.SetWetting(_accumulatedWetting);
        PrecipitationController.WettingChangedEventField?.Invoke(__instance.Wetting);
        return false;
    }

    public static void Forget(PrecipitationController controller)
    {
        if (_controller == controller.Pointer)
        {
            _controller = IntPtr.Zero;
        }
    }

    private static float GetChange(float rain, float cloudiness, Vector2 wind, float dryingSpeed)
    {
        if (rain > 0f)
        {
            return Time.deltaTime * rain / SecondsToGetWet;
        }

        var drying = wind.magnitude * 0.3f + (1f - cloudiness) * 0.1f + 1f;
        return drying * -dryingSpeed * Time.deltaTime / SecondsToDry;
    }
}
