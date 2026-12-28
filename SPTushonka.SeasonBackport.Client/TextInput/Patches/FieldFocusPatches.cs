using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI.Builds;
using EFT.UI.Ragfair;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.TextInput.Patches;

public class BuildNameFocusPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(EditBuildNameWindow), nameof(EditBuildNameWindow.Show));
    }

    [PatchPostfix]
    public static void PatchPostfix(EditBuildNameWindow __instance)
    {
        __instance._inputField.ActivateInputField();
    }
}

public class ItemHandoverFocusPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(HandoverExchangeableItemsWindow), nameof(HandoverExchangeableItemsWindow.Show));
    }

    [PatchPostfix]
    public static void PatchPostfix(HandoverExchangeableItemsWindow __instance)
    {
        __instance._inputField.ActivateInputField();
    }
}

public class MoneyHandoverFocusPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.DeclaredMethod(typeof(HandoverRagfairMoneyWindow), nameof(HandoverRagfairMoneyWindow.Show));
    }

    [PatchPostfix]
    public static void PatchPostfix(HandoverRagfairMoneyWindow __instance)
    {
        __instance._inputField.ActivateInputField();
    }
}

public class OfferPriceFocusPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(AddOfferWindow), nameof(AddOfferWindow.ItemSelectionChanged));
    }

    [PatchPrefix]
    public static void PatchPrefix(AddOfferWindow __instance, Item item, bool selected, out bool __state)
    {
        var current = __instance._selectedItem;
        __state = selected && (current == null || current.StringTemplateId != item.StringTemplateId);
    }

    [PatchPostfix]
    public static void PatchPostfix(AddOfferWindow __instance, bool __state)
    {
        if (!__state)
        {
            return;
        }

        var view = __instance._rubRequirementView;
        if (view == null && __instance._dynamicRequirementViews.Count > 0)
        {
            view = __instance._dynamicRequirementViews[0];
        }

        if (view != null)
        {
            view._inputField.ActivateInputField();
        }
    }
}
