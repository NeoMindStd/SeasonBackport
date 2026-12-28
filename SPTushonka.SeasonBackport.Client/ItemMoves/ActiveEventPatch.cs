using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ItemMoves;

public class ActiveEventPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemController), nameof(ItemController.RemoveActiveEvent));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ItemController __instance, ItemEventArgs __0)
    {
        if (__0.Item.CurrentAddress != null)
        {
            return true;
        }

        __instance.ActiveEvents.Remove(__0);
        __instance.SafeActiveEventsChanged(__0);
        return false;
    }
}
