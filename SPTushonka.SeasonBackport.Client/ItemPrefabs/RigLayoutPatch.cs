using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ItemPrefabs;

public class RigLayoutPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ContainedGridsView), nameof(ContainedGridsView.CreateGrids));
    }

    [PatchPrefix]
    public static void PatchPrefix(Item item)
    {
        var layout = item.GetItemComponent<GridLayoutComponent>();
        if (layout != null)
        {
            ItemAssets.AddToCache<ContainedGridsView>("UI/Rig Layouts/", layout.Template.LayoutName);
        }
    }
}
