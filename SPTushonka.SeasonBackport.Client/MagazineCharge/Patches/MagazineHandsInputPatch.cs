using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class MagazineHandsInputPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PlayerOwner), nameof(PlayerOwner.RefreshHandsController));
    }

    [PatchPostfix]
    public static void Postfix(PlayerOwner __instance)
    {
        var controller = __instance.Player.HandsController?.TryCast<MagazineChargeHandsController>();
        if (controller != null)
        {
            __instance.HandsInputTranslator = new MagazineChargeInputTranslator(controller);
        }
    }
}
