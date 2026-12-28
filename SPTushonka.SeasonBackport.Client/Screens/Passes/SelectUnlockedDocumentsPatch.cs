using System;
using System.Reflection;
using EFT.InventoryLogic;
using EFT.SeasonBP;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SelectedDocuments = Il2CppSystem.Collections.Generic.Dictionary<EFT.InventoryLogic.BattlePassItem, int>;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class SelectUnlockedDocumentsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassController), nameof(BattlePassController.SelectItems));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BattlePassController __instance, Item sourceItem, int neededCount, SelectedDocuments selectedItems)
    {
        foreach (var document in __instance.GetItemsList(sourceItem.TemplateId))
        {
            if (neededCount <= 0)
            {
                break;
            }

            if (document.PinLockState == EItemPinLockState.Locked)
            {
                continue;
            }

            var count = Math.Min(neededCount, document.StackObjectsCount);
            selectedItems.Add(document, count);
            neededCount -= count;
        }

        return false;
    }
}
