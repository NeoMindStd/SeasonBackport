using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;
using UnityEngine.EventSystems;

namespace SPTushonka.SeasonBackport.QuickSlots;

public class QuickSlotAmmoRotationPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(QuickSlotItemView), nameof(QuickSlotItemView.UpdateScale));
    }

    [PatchPostfix]
    public static void PatchPostfix(QuickSlotItemView __instance)
    {
        var image = __instance.MainImage;
        var scale = __instance._iconScale;
        if (scale == null || !scale.HasValue || !image.gameObject.activeSelf || __instance.Item?.TryCast<Ammo>() == null)
        {
            return;
        }

        var size = image.rectTransform.rect.size;
        var space = scale.Value;
        image.transform.localRotation = Quaternion.identity;
        image.transform.localScale = Vector3.one * Mathf.Min(space.x / Mathf.Abs(size.x), space.y / Mathf.Abs(size.y));
    }
}

public class QuickSlotCountPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(QuickSlotItemView), nameof(QuickSlotItemView.TryGetResourceText));
    }

    [PatchPostfix]
    public static void PatchPostfix(Item __0, ref string __1, ref bool __result)
    {
        if (__result)
        {
            return;
        }

        if (__0.StackObjectsCount > 1)
        {
            __1 = $"<color=#FFFFFF>{__0.StackObjectsCount}</color>";
            __result = true;
        }
        else if (__0.TryCast<Ammo>() != null)
        {
            __1 = string.Empty;
            __result = true;
        }
    }
}

// Without a dragged picture the drag was cancelled before, and the item stays in its slot
public class QuickSlotCancelledDragPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(QuickSlotItemView), nameof(QuickSlotItemView.OnEndDrag));
    }

    [PatchPrefix]
    public static bool PatchPrefix(QuickSlotItemView __instance, PointerEventData __0)
    {
        if (__instance.DraggedItemView != null)
        {
            return true;
        }

        if (__0.button != PointerEventData.InputButton.Left)
        {
            return false;
        }

        var view = __0.pointerEnter == null ? null : __0.pointerEnter.GetComponentInParent<ItemView>();
        if (view != null && view.ItemContext != null)
        {
            view.ItemContext.InventoryError = null;
        }

        __instance._lastKnownMouseEvent = null;
        return false;
    }
}
