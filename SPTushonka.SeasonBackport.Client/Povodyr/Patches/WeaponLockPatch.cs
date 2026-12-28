using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Povodyr.Patches;

public class WeaponLockPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotWeaponSelector), nameof(BotWeaponSelector.TryChangeToSlot));
    }

    [PatchPrefix]
    private static bool PatchPrefix(BotWeaponSelector __instance, EquipmentSlot slot, ref bool __result)
    {
        if (
            PovodyrRaid.Find(__instance._owner) is not BossPovadyrLayersStrategy strategy
            || strategy.Boss.WeaponSelector.CanChangeToSlot(slot)
        )
        {
            return true;
        }

        __result = false;
        return false;
    }
}
