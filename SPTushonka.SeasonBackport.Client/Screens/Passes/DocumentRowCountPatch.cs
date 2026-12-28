using System.Reflection;
using EFT.UI.Seasons;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class DocumentRowCountPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassBaseItemView), nameof(BattlePassBaseItemView.GetItemsCount));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BattlePassBaseItemView __instance, ref int __result)
    {
        __result = __instance.Controller.GetItemsCount(__instance._document.Item);
        return false;
    }
}
