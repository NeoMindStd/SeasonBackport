using System.Reflection;
using EFT.Hideout;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.ChangedAssets.Patches;

public class RaveStylePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(HideoutCustomizationItemsInstaller), nameof(HideoutCustomizationItemsInstaller.SetItem));
    }

    [PatchPrefix]
    public static void PatchPrefix(StashItemModel itemObject)
    {
        if (itemObject != null && itemObject.name.Contains("_Rave"))
        {
            ChainFence.ChangeStyle(itemObject);
        }
    }
}
