using System.Reflection;
using EFT.Communications;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MultiSelect.Patches;

public class EquipItemPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.EquipItem));
    }

    [PatchPrefix]
    public static bool PatchPrefix(
        ItemUiContext __instance,
        Item item,
        ref Il2CppSystem.Threading.Tasks.Task __result,
        out InventoryEquipment __state
    )
    {
        __state = __instance._equipment;
        var equipment = QuickEquip.GetEquipment(__instance);
        if (equipment == null)
        {
            return true;
        }

        var isEquipped = equipment.IsItemEquipped(item);
        if (isEquipped || equipment.FindSlotToPickUp(item) == null)
        {
            var text = MultiSelectTexts.Get(isEquipped ? MultiSelectTexts.AlreadyEquipped : MultiSelectTexts.NoFreeSlot);
            NotificationManager.DisplayWarningNotification(text);
            __result = Il2CppSystem.Threading.Tasks.Task.CompletedTask;
            return false;
        }

        if (__state == null)
        {
            __instance._equipment = equipment;
        }

        return true;
    }

    [PatchFinalizer]
    public static void PatchFinalizer(ItemUiContext __instance, InventoryEquipment __state)
    {
        if (__state == null)
        {
            __instance._equipment = null;
        }
    }
}
