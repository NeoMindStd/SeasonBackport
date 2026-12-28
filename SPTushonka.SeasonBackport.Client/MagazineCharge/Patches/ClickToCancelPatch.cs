using System.Reflection;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine.EventSystems;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class ClickToCancelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.OnClick));
    }

    [PatchPrefix]
    public static bool Prefix(ItemView __instance, PointerEventData.InputButton button, bool doubleClick)
    {
        if (button != PointerEventData.InputButton.Left || InventoryModifiers.Ctrl || InventoryModifiers.Alt)
        {
            return true;
        }

        if ((doubleClick && !InventoryModifiers.Shift) || !MagazineCharger.IsUsing(__instance.Item))
        {
            return true;
        }

        MagazineCharger.Cancel();
        return false;
    }
}
