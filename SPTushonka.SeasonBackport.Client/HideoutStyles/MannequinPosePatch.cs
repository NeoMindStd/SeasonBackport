using System.Reflection;
using EFT.Hideout;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.HideoutStyles;

public class MannequinPosePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(InventoryEquipmentStashLoader), nameof(InventoryEquipmentStashLoader.UpdateAnimator));
    }

    // The game only loads its own animator while this field is empty
    [PatchPrefix]
    public static void PatchPrefix(InventoryEquipmentStashLoader __instance)
    {
        if (__instance._mannequinAnimatorController == null)
        {
            __instance._mannequinAnimatorController = HideoutStylesFeature.LoadPoses();
        }
    }
}
