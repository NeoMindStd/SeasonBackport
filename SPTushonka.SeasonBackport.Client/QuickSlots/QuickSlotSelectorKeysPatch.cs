using System.Reflection;
using EFT.InputSystem;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.QuickSlots;

public class QuickSlotSelectorKeysPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(QuickSlotView), nameof(QuickSlotView.TranslateCommand));
    }

    [PatchPostfix]
    public static void PatchPostfix(QuickSlotView __instance, ECommand __0, ref InputNode.ETranslateResult __result)
    {
        if (__0 is not (ECommand.NextMagazine or ECommand.PreviousMagazine) || !__instance._isSlotButtonPressed)
        {
            return;
        }

        var item = __instance.Item;
        if (item != null && __instance.TryShowSelectorCommand?.Invoke(__instance.BoundIndex, item) == true)
        {
            __result = InputNode.ETranslateResult.BlockAll;
        }
    }
}
