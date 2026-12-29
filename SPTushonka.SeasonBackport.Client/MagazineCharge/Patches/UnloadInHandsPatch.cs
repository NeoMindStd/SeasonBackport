using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using Il2CppTask = Il2CppSystem.Threading.Tasks.Task;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class UnloadInHandsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.UnloadAmmo));
    }

    [PatchPrefix]
    public static bool Prefix(ItemUiContext __instance, ItemContext itemContext, ref Il2CppTask __result)
    {
        var magazine = itemContext.Item?.TryCast<Magazine>();
        if (magazine == null)
        {
            return true;
        }

        if (!__instance._itemController.HasUninterruptibleAction())
        {
            if (itemContext.ViewType == EItemViewType.InventoryDuringMatching)
            {
                return true;
            }

            var player = __instance._inventoryController?.TryCast<Player.PlayerInventoryController>()?.Player;
            if (player == null || !MagazineCharger.TryUnload(player, magazine))
            {
                return true;
            }
        }

        __result = Il2CppTask.CompletedTask;
        return false;
    }
}
