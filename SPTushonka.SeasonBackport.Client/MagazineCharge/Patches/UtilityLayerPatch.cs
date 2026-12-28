using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

public class UtilityLayerPatch : ModulePatch
{
    private const float MaxDistance = 70f;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.AdjustUtilityLayerWeight));
    }

    // Runs for every player in every frame. The original only bends the arm while the inventory is open
    [PatchPrefix]
    public static bool PatchPrefix(Player __instance, float __0)
    {
        if (!MagazineHandsController.IsInUse || __0 > MaxDistance)
        {
            return true;
        }

        var hands = __instance.HandsController?.TryCast<MagazineHandsController>();
        if (hands == null || !hands.IsInventoryOpen() || __instance._markers[0] == null || __instance._vestMarker == null)
        {
            return true;
        }

        __instance._utilityLayerWeight = Mathf.Lerp(__instance._utilityLayerWeight, 0f, Time.deltaTime * __instance.UtilityLayerLerpSpeed);
        __instance.BodyAnimatorCommon.SetLayerWeight(__instance.PlayerAnimator.UtilityOperationLayer, __instance._utilityLayerWeight);
        return false;
    }
}
