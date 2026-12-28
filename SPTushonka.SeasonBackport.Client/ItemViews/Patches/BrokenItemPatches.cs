using System;
using System.Reflection;
using EFT.InventoryLogic;
using EFT.UI.DragAndDrop;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.ItemViews.Patches;

public class BrokenGridItemPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GridView), nameof(GridView.PrepareItems));
    }

    [PatchPrefix]
    public static bool PatchPrefix(GridView __instance)
    {
        var grid = __instance.Grid;
        foreach (var (item, location) in grid.ContainedItems)
        {
            try
            {
                Prepare(__instance, item, location);
            }
            catch (Exception exception)
            {
                ItemViewsFeature.Log.LogError(
                    $"{__instance.name}: can't create view for {item} (template {item.TemplateId}) in grid {grid.ID}\n{exception}"
                );
            }
        }

        return false;
    }

    private static void Prepare(GridView view, Item item, LocationInGrid location)
    {
        if (view._filterPanel != null && view._itemController.SearchController.IsItemKnown(item, item.Parent))
        {
            view._filterPanel.RegisterItem(item);
        }

        if (!view.IsMagnified)
        {
            view.CreateItemView(item, location, view._itemUiContext);
        }
    }
}

public class BrokenItemViewPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ItemView), nameof(ItemView.Init));
    }

    [PatchPrefix]
    public static bool PatchPrefix(ItemView __instance)
    {
        try
        {
            __instance.UpdateStaticInfo();
            __instance.UpdateInfo();
            __instance.UpdateDogtagInfo();
            __instance.UpdateCompoundItemInfo();
            __instance.SetQuestItemViewPanel();
        }
        catch (Exception exception)
        {
            ItemViewsFeature.Log.LogError($"{__instance.name}: can't display {__instance.Item}\n{exception}");
            __instance.MainImage.color = Color.red;
        }

        __instance.RegisterItemView();
        __instance.gameObject.SetActive(true);
        return false;
    }
}
