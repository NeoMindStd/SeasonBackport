using System.Reflection;
using EFT.InputSystem;
using EFT.UI;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine.EventSystems;

namespace SPTushonka.SeasonBackport.MultiSelect.Patches;

public class ViewRegisteredPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.Init));
    }

    [PatchPostfix]
    public static void PatchPostfix(ItemView __instance)
    {
        if (__instance is GridItemView view)
        {
            MultiSelectSelection.Register(view);
        }
    }
}

public class ViewKilledPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.Kill));
    }

    [PatchPrefix]
    public static void PatchPrefix(ItemView __instance)
    {
        MultiSelectSelection.Unregister(__instance);
    }
}

public class UpdatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.Update));
    }

    [PatchPostfix]
    public static void PatchPostfix(ItemUiContext __instance)
    {
        ItemMultiSelectController.Update(__instance);
    }
}

public class PointerDownPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.OnPointerDown));
    }

    [PatchPrefix]
    public static void PatchPrefix(ItemView __instance, PointerEventData eventData)
    {
        if (
            MultiSelectSelection.Count > 0
            && eventData.button == PointerEventData.InputButton.Left
            && !InventoryModifiers.Shift
            && MultiSelectSelection.Find(__instance.Item) == null
        )
        {
            MultiSelectSelection.Clear();
        }
    }
}

public class CanDragPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.CanDrag));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ItemView __instance, ref bool __result)
    {
        if (!ItemMultiSelectController.IsAvailable)
        {
            return true;
        }

        if (!InventoryModifiers.Shift && !MultiSelectMarquee.IsOpen && (__instance.Item == null || !MoveRunner.IsLocked(__instance.Item)))
        {
            return true;
        }

        __result = false;
        return false;
    }
}

public class ModifierClickPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.OnClick));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ItemView __instance, PointerEventData.InputButton button, bool doubleClick)
    {
        if (button != PointerEventData.InputButton.Left)
        {
            return true;
        }

        var hasModifier = InventoryModifiers.Ctrl || InventoryModifiers.Shift || (InventoryModifiers.Alt && !doubleClick);
        return !hasModifier || !ModifierClicks.TryHandle(__instance);
    }
}

public class CommandPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.TranslateCommand));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ItemUiContext __instance, ECommand command, ref InputNode.ETranslateResult __result)
    {
        var hovered = __instance.CurrentItemContext;
        if (command != ECommand.ThrowItem || hovered == null || !MultiSelectDiscard.TryDiscard(__instance, hovered.Item))
        {
            return true;
        }

        __result = InputNode.ETranslateResult.Block;
        return false;
    }

    [PatchPostfix]
    public static void PatchPostfix(ECommand command, ref InputNode.ETranslateResult __result)
    {
        if (command == ECommand.Escape && __result == InputNode.ETranslateResult.Ignore && MultiSelectSelection.Count > 0)
        {
            MultiSelectSelection.Clear();
            __result = InputNode.ETranslateResult.Block;
        }
    }
}
