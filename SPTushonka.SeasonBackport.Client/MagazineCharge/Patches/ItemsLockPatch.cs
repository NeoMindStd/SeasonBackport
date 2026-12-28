using System.Reflection;
using Diz.LanguageExtensions;
using EFT;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MagazineCharge.Patches;

public class ItemsLockPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player.PlayerInventoryController), nameof(Player.PlayerInventoryController.CheckItemAction));
    }

    [PatchPostfix]
    public static void PatchPostfix(Player.PlayerInventoryController __instance, Item __0, ref Option __result)
    {
        if (!__result.Failed && __0.CurrentAddress != null && MagazineCharger.IsLocked(__instance, __0))
        {
            __result = new Option(new PlayerIsBusyError(__0, __instance.RootItem.GetRootItem()));
        }
    }
}
