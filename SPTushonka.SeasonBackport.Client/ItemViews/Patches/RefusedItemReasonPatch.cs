using System.Reflection;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ItemViews.Patches;

// The game shows a red cell without a reason when the item itself refuses to move
public class RefusedItemReasonPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GridView), nameof(GridView.CanAccept));
    }

    [PatchPostfix]
    public static void PatchPostfix(GridView __instance, DragItemContext itemContext, ref OperationResult operation, bool __result)
    {
        var grid = __instance.Grid;
        if (__result || operation?.Error != null || grid == null || __instance._nonInteractable || itemContext.ItemAddress == null)
        {
            return;
        }

        var item = itemContext.Item;
        var location = itemContext.IgnoreLocation ? grid.FindFreeSpace(item) : __instance.CalculateItemLocation(itemContext);
        if (location == null)
        {
            return;
        }

        var check = item.CheckAction(grid.CreateItemAddress(location));
        if (check.Failed)
        {
            operation = new OperationResult(check.Error);
        }
    }
}
