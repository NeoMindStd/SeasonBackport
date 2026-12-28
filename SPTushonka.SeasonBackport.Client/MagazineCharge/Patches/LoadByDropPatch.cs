using System.Reflection;
using EFT;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using Il2CppTask = Il2CppSystem.Threading.Tasks.Task;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class LoadByDropPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GridView), nameof(GridView.AcceptItem));
    }

    [PatchPrefix]
    public static bool Prefix(GridView __instance, DragItemContext itemContext, ItemContext targetItemContext, ref Il2CppTask __result)
    {
        var ammo = itemContext.Item?.TryCast<Ammo>();
        if (ammo == null)
        {
            return true;
        }

        var player = __instance._itemController?.TryCast<Player.PlayerInventoryController>()?.Player;
        var magazine = __instance.GetTargetItem(targetItemContext)?.TryCast<Magazine>();
        if (player == null || magazine == null || !MagazineCharger.TryLoad(player, ammo, magazine))
        {
            return true;
        }

        __result = Il2CppTask.CompletedTask;
        return false;
    }
}
