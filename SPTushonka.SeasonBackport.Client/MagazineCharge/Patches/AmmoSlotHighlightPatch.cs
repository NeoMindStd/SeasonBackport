using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class AmmoSlotHighlightPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(InventoryScreenQuickAccessPanel), nameof(InventoryScreenQuickAccessPanel.RefreshSelection));
    }

    [PatchPrefix]
    public static void Prefix(ref Item itemInHands)
    {
        var ammo = MagazineCharger.AmmoInHands;
        if (ammo != null)
        {
            itemInHands = ammo;
        }
    }
}
