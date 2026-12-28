using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

public class EquipmentSearchPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EquipItemWindow), nameof(EquipItemWindow.CheckFilter));
    }

    [PatchPostfix]
    public static void PatchPostfix(EquipItemWindow __instance)
    {
        var views = __instance._viewList;
        for (var i = 0; i < views.Count; i++)
        {
            if (views.ViewAt(i).gameObject.activeSelf)
            {
                __instance._placeHolder.SetActive(false);
                return;
            }
        }

        __instance._placeHolder.SetActive(true);
    }
}
