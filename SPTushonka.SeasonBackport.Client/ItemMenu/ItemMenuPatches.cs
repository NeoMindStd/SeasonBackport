using System.Reflection;
using Comfort.Common;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using Il2CppSystem.Collections.Generic;
using Il2CppSystem.Linq;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.ItemMenu;

public class ItemMenuActivePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemContextInteractionsSwitcher), nameof(ItemContextInteractionsSwitcher.IsActive));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ItemContextInteractionsSwitcher __instance, EItemInfoButton button, ref bool __result)
    {
        var entry = ItemMenuEntries.Find(button);
        if (entry == null)
        {
            return true;
        }

        __result = (!__instance._examinationRequired || __instance.Examined) && entry.IsActive(__instance);
        return false;
    }
}

public class ItemMenuInteractivePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemContextInteractionsSwitcher), nameof(ItemContextInteractionsSwitcher.IsInteractive));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ItemContextInteractionsSwitcher __instance, EItemInfoButton button, ref IResult __result)
    {
        var entry = ItemMenuEntries.Find(button);
        if (entry == null)
        {
            return true;
        }

        var error = __instance._itemController.HasItemBlockInteractionsAction(__instance._item) ? string.Empty : entry.GetError(__instance);
        __result = error == null ? SuccessfulResult.New : new FailedResult(error, 0);
        return false;
    }
}

public class ItemMenuSubMenuListPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.PropertyGetter(
            typeof(BaseInventoryItemContextInteractions),
            nameof(BaseInventoryItemContextInteractions.SubInteractions)
        );
    }

    [PatchPostfix]
    public static void PatchPostfix(ref IEnumerable<EItemInfoButton> __result)
    {
        __result = Enumerable.Concat(__result, ItemMenuEntries.Buttons);
    }
}

public class ItemMenuSubMenuPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(BaseInventoryItemContextInteractions),
            nameof(BaseInventoryItemContextInteractions.CreateSubInteractions)
        );
    }

    [PatchPrefix]
    public static bool PatchPrefix(
        BaseInventoryItemContextInteractions __instance,
        EItemInfoButton parentInteraction,
        ISubInteractionsWrapper subInteractionsWrapper
    )
    {
        DynamicInteractionTooltips.Clear();
        var entry = ItemMenuEntries.Find(parentInteraction);
        if (entry == null)
        {
            return true;
        }

        subInteractionsWrapper.SetSubInteractions(entry.CreateSubInteractions(__instance.Item, __instance.ItemUiContext));
        return false;
    }
}

public class ItemMenuClickPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(BaseInventoryItemContextInteractions),
            nameof(BaseInventoryItemContextInteractions.ExecuteInteractionInternal)
        );
    }

    [PatchPrefix]
    public static bool PatchPrefix(EItemInfoButton interaction)
    {
        return ItemMenuEntries.Find(interaction) == null;
    }
}

public class ItemMenuCaptionPatch : ModulePatch
{
    internal static SimpleContextMenuButton LastButton { get; private set; }

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(InteractionButtonsContainer),
            nameof(InteractionButtonsContainer.CreateContextButton),
            [
                typeof(string),
                typeof(string),
                typeof(SimpleContextMenuButton),
                typeof(RectTransform),
                typeof(Sprite),
                typeof(Il2CppSystem.Action),
                typeof(Il2CppSystem.Action),
                typeof(bool),
                typeof(bool),
            ]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(ref string key, ref string caption, ref Sprite sprite)
    {
        var entry = ItemMenuEntries.Find(key);
        if (entry == null)
        {
            return;
        }

        key = entry.Name;
        caption = entry.Name;
        sprite = EmbeddedSprites.Get(entry.Icon);
    }

    [PatchPostfix]
    public static void PatchPostfix(SimpleContextMenuButton __result)
    {
        LastButton = __result;
    }
}

public class ItemMenuTooltipPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(InteractionButtonsContainer), nameof(InteractionButtonsContainer.CreateDynamicContextButton));
    }

    [PatchPostfix]
    public static void PatchPostfix(DynamicContextInteraction interaction)
    {
        var button = ItemMenuCaptionPatch.LastButton;
        if (!interaction.HasTooltip(out var tooltip) || button == null)
        {
            return;
        }

        button._lockReason = tooltip;
        button._displayTooltip = true;
    }
}
