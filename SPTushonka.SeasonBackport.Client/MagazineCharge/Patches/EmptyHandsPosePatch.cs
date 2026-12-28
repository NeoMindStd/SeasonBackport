using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class EmptyHandsPosePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player), nameof(Player.GetWeaponAnimationType));
    }

    [PatchPostfix]
    public static void Postfix(Player.AbstractHandsController handsController, ref PlayerAnimator.EWeaponAnimationType __result)
    {
        if (handsController?.TryCast<MagazineHandsController>() != null)
        {
            __result = PlayerAnimator.EWeaponAnimationType.EmptyHands;
        }
    }
}
