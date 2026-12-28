using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

public class QuickDrawPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(Player),
            nameof(Player.Proceed),
            [typeof(Weapon), typeof(Callback<IFirearmHandsController>), typeof(bool)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(Player __instance, Weapon __0)
    {
        if (
            __instance.HandsController?.TryCast<MagazineHandsController>() == null
            || __instance.MovementContext.IsInPronePose
            || __0.Parent == null
        )
        {
            return;
        }

        var holster = __instance.InventoryController.Inventory.Equipment.GetSlot(EquipmentSlot.Holster);
        if (holster.Equals(__0.Parent.Container))
        {
            __instance.QuickdrawWeaponFast = true;
            __instance.QuickdrawTime = GameHelper.PastTime;
        }
    }
}
