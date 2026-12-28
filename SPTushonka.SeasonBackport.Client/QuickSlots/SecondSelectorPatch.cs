using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.QuickSlots;

public class SecondSelectorPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(InventoryScreenQuickAccessPanel), nameof(InventoryScreenQuickAccessPanel.TryShowSelectors));
    }

    // Harmony runs every prefix. For ammo MagazineSelectorPatch may have opened the selector just now
    [PatchPrefix]
    public static bool PatchPrefix(InventoryScreenQuickAccessPanel __instance, Item item, ref bool __result)
    {
        if (!__instance.ammoSelector.IsShown || item?.TryCast<Ammo>() != null)
        {
            return true;
        }

        __result = false;
        return false;
    }
}
