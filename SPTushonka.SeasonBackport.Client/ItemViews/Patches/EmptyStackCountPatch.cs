using System.Reflection;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ItemViews.Patches;

public class EmptyStackCountPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GridItemView), nameof(GridItemView.SetCountValue));
    }

    [PatchPrefix]
    public static bool PatchPrefix(GridItemView __instance)
    {
        var item = __instance.Item;
        return item.UnlimitedCount || item.StackObjectsCount > 1;
    }
}
