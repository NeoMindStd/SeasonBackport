using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EFT.InventoryLogic;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.SeasonBackport.MultiSelect;
using UnityEngine;

namespace EFT.UI;

public static class MultiSelectContextInteractions
{
    private static ItemUiContext _uiContext;
    private static ItemContext _clicked;
    private static string _loadCaption;
    private static LoadMagContextInteractions _loadMenu;

    public static bool TryShow(ItemUiContext uiContext, ItemContext clicked, Vector2 position)
    {
        _loadCaption = null;
        if (!MultiSelectSelection.IsPack(clicked.Item))
        {
            return false;
        }

        var controller = uiContext._itemController;
        var discard = 0;
        foreach (var entry in MultiSelectSelection.Items)
        {
            if (controller.CanThrow(entry.Item))
            {
                discard++;
            }
        }

        var unload = Count(CanUnload);
        var load = IsSameTemplate() && Count(IsLooseMagazine) == MultiSelectSelection.Count ? Count(CanLoad) : 0;
        if (unload != MultiSelectSelection.Count)
        {
            unload = 0;
        }

        if (unload == 0 && load == 0 && discard == 0)
        {
            return false;
        }

        _uiContext = uiContext;
        _clicked = clicked;
        BaseEmptyContextInteractions menu = new(uiContext);
        if (unload > 0)
        {
            AddEntry(menu, "UnloadAmmo", GetCaption(MultiSelectTexts.UnloadAmmo, "UnloadAmmo", unload), () => _ = UnloadAsync());
        }

        if (load > 0)
        {
            _loadCaption = GetCaption(MultiSelectTexts.LoadAmmo, "LoadAmmo", load);
            menu.AddDynamicInteraction("LoadAmmo", _loadCaption, (Action)(() => { }), GetIcon("LoadAmmo"));
        }

        if (discard > 0)
        {
            AddEntry(
                menu,
                "Discard",
                GetCaption(MultiSelectTexts.Discard, "DISCARD", discard),
                () => MultiSelectDiscard.TryDiscard(uiContext, clicked.Item)
            );
        }

        uiContext.ContextMenu.Show(
            position,
            menu,
            (Il2CppSystem.Collections.Generic.IReadOnlyDictionary<BaseEmptyContextInteractions.EEmptyEnum, string>)null,
            clicked.Item
        );
        return true;
    }

    public static void OnButtonCreated(InteractionButtonsContainer container, string key, SimpleContextMenuButton button)
    {
        if (_loadCaption == null || key != _loadCaption || _clicked.Item is not Magazine magazine)
        {
            return;
        }

        button._subMenuArrow.enabled = true;
        button._onHover = (Action)(
            () =>
            {
                container._subMenuButton = button;
                container.CloseSubMenu();
                _loadMenu = new LoadMagContextInteractions(magazine, _clicked, _uiContext);
                container.SetSubInteractions(_loadMenu);
            }
        );
    }

    public static bool TryLoad(LoadMagContextInteractions menu, string ammoTemplateId)
    {
        if (!menu.IsSame(_loadMenu))
        {
            return false;
        }

        _uiContext.ContextMenu.Close();
        _ = LoadAsync(ammoTemplateId);
        return true;
    }

    private static void AddEntry(BaseEmptyContextInteractions menu, string icon, string caption, Action select)
    {
        menu.AddDynamicInteraction(icon, caption, select, GetIcon(icon));
    }

    private static string GetCaption(string key, string singleKey, int count)
    {
        return count > 1 ? MultiSelectTexts.Format(key, count) : singleKey;
    }

    private static Sprite GetIcon(string name)
    {
        return Resources.Load<Sprite>($"{InteractionButtonsContainer.ICONS_PATH.TrimEnd('/')}/{name}");
    }

    private static async Task UnloadAsync()
    {
        try
        {
            var uiContext = _uiContext;
            if (Count(CanUnload) != MultiSelectSelection.Count)
            {
                return;
            }

            List<SelectedItem> entries = [.. MultiSelectSelection.Items];
            foreach (var entry in entries)
            {
                if (!ItemMultiSelectController.IsAvailable)
                {
                    return;
                }

                var context = entry.CreateContext();
                await uiContext.UnloadAmmo(context).AsManaged();
                context.Dispose();
            }
        }
        catch (Exception exception)
        {
            MultiSelectFeature.Log.LogError(exception);
        }
    }

    private static async Task LoadAsync(string ammoTemplateId)
    {
        try
        {
            var uiContext = _uiContext;
            if (Count(IsLooseMagazine) != MultiSelectSelection.Count || !IsSameTemplate())
            {
                return;
            }

            List<SelectedItem> entries = [.. MultiSelectSelection.Items];
            foreach (var entry in entries)
            {
                if (!ItemMultiSelectController.IsAvailable)
                {
                    return;
                }

                if (CanLoad(entry.Item))
                {
                    await uiContext.LoadAmmoByType((Magazine)entry.Item, ammoTemplateId).AsManaged();
                }
            }
        }
        catch (Exception exception)
        {
            MultiSelectFeature.Log.LogError(exception);
        }
    }

    private static int Count(Func<Item, bool> matches)
    {
        var count = 0;
        foreach (var entry in MultiSelectSelection.Items)
        {
            if (matches(entry.Item))
            {
                count++;
            }
        }

        return count;
    }

    private static bool IsSameTemplate()
    {
        var templateId = MultiSelectSelection.Items[0].Item.StringTemplateId;
        foreach (var entry in MultiSelectSelection.Items)
        {
            if (entry.Item.StringTemplateId != templateId)
            {
                return false;
            }
        }

        return true;
    }

    private static bool IsLooseMagazine(Item item)
    {
        return item is Magazine && item.CurrentAddress?.Container is not Slot;
    }

    private static bool CanUnload(Item item)
    {
        return IsLooseMagazine(item) && ((Magazine)item).Count > 0;
    }

    private static bool CanLoad(Item item)
    {
        return IsLooseMagazine(item) && ((Magazine)item).Count < ((Magazine)item).MaxCount;
    }
}
