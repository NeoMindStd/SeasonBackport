using System.Reflection;
using EFT.InputSystem;
using EFT.InventoryLogic;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.MultiSelect.Patches;

public class ContextMenuPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.ShowContextMenu));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ItemUiContext __instance, ItemContext itemContext, Vector2 position)
    {
        return !MultiSelectContextInteractions.TryShow(__instance, itemContext, position);
    }
}

public class ContextButtonPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools
            .GetDeclaredMethods(typeof(InteractionButtonsContainer))
            .Find(method => method.Name == nameof(InteractionButtonsContainer.CreateContextButton) && !method.IsGenericMethod);
    }

    [PatchPostfix]
    public static void PatchPostfix(InteractionButtonsContainer __instance, string key, SimpleContextMenuButton __result)
    {
        MultiSelectContextInteractions.OnButtonCreated(__instance, key, __result);
    }
}

public class LoadMagazinePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LoadMagContextInteractions), nameof(LoadMagContextInteractions.Load));
    }

    [PatchPrefix]
    public static bool PatchPrefix(
        LoadMagContextInteractions __instance,
        string ammoTemplateId,
        ref Il2CppSystem.Threading.Tasks.Task __result
    )
    {
        if (!MultiSelectContextInteractions.TryLoad(__instance, ammoTemplateId))
        {
            return true;
        }

        __result = Il2CppSystem.Threading.Tasks.Task.CompletedTask;
        return false;
    }
}

public class DiscardPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemUiContext), nameof(ItemUiContext.ThrowItem));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ItemUiContext __instance, Item item, ref Il2CppSystem.Threading.Tasks.Task __result)
    {
        if (!MultiSelectDiscard.TryDiscard(__instance, item))
        {
            return true;
        }

        __result = Il2CppSystem.Threading.Tasks.Task.CompletedTask;
        return false;
    }
}

public class BlockedAcceptPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BaseMessageWindow), nameof(BaseMessageWindow.TranslateCommand));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BaseMessageWindow __instance, ECommand command, ref InputNode.ETranslateResult __result)
    {
        if (command != ECommand.Enter || !MultiSelectDiscard.IsBlocked(__instance))
        {
            return true;
        }

        __result = InputNode.ETranslateResult.Block;
        return false;
    }
}
