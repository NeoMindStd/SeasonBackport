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
    public static void Postfix(PlayerOwner __instance, IHandsController controller)
    {
        var magazineController = controller?.TryCast<MagazineChargeHandsController>();
        if (magazineController != null)
        {
            __instance.HandsInputTranslator = new MagazineChargeInputTranslator(magazineController);
        }
    }
}
