using System.Reflection;
using Diz.LanguageExtensions;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

internal class MagazineBusyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Magazine), nameof(Magazine.ApplyItem));
    }

    [PatchPrefix]
    public static bool Prefix(Magazine __instance, ItemController itemController, Item item, ref OperationResult __result)
    {
        if (item?.TryCast<Ammo>() == null || !itemController.HasUninterruptibleAction())
        {
            return true;
        }

        // The original has its own errors for these
        if (!itemController.Examined(item) || !itemController.Examined(__instance) || __instance.Parent.Container?.TryCast<Slot>() != null)
        {
            return true;
        }

        __result = new OperationResult(new PlayerIsBusyError(item, __instance));
        return false;
    }
}
