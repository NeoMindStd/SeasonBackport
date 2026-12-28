using System;
using EFT.InventoryLogic;
using EFT.UI;
using UnityEngine.UI;
using EPriorityWindowMode = EFT.Settings.Game.GameSettingsGroup.EPriorityWindowMode;

namespace SPTushonka.SeasonBackport.Screens.Stash;

internal static class SortingTablePriority
{
    private static SortingTableWindow _window;
    private static GridWindow _template;
    private static GridWindowContext _target;
    private static ToggleButton _button;
    private static Image _border;
    private static Image _header;

    public static void Show(SortingTableWindow window, ItemContext itemContext, ItemUiContext uiContext, WindowContext windowContext)
    {
        if (_window != window)
        {
            AddParts(window, uiContext._gridWindowTemplate);
        }

        SetSelected(IsTarget(uiContext));
        Il2CppSystem.Action clear = (Action)(() => Clear(itemContext, uiContext));
        window.UI.AddDisposable(clear);

        var mode = uiContext.CurrentPriorityGridWindowMode;
        var hasButton = mode == EPriorityWindowMode.Manual && GridWindowContext.CanSelectGridWindow(itemContext);
        _button.gameObject.SetActive(hasButton);
        if (hasButton)
        {
            window.UI.SubscribeEvent(
                _button.OnToggle,
                (Action<bool>)(selected => uiContext.SetGridWindowSelectedAsTarget(_target, itemContext, selected))
            );
        }

        if (mode == EPriorityWindowMode.Auto)
        {
            windowContext.add_OnSelected((Action)(() => uiContext.SetGridWindowSelectedAsTarget(_target, itemContext, true)));
            uiContext.SetGridWindowSelectedAsTarget(_target, itemContext, true);
        }

        windowContext.add_OnClose((Action)(() => SelectNext(uiContext, window)));
    }

    /// <summary>
    ///     Find the sorting table when it becomes the top container window once another one closes
    /// </summary>
    /// <param name="closing">Container window that closes</param>
    /// <returns>Context of the table, or null when another window comes next</returns>
    public static WindowContext FindTableBehind(GridWindow closing)
    {
        var uiContext = ItemUiContext.Instance;
        if (uiContext == null || uiContext.CurrentPriorityGridWindowMode != EPriorityWindowMode.Auto || !IsOpen(uiContext, closing))
        {
            return null;
        }

        var next = FindNext(uiContext, closing);
        return next?.Window is SortingTableWindow ? next.WindowContext : null;
    }

    private static void SelectNext(ItemUiContext uiContext, UIInputNode closing)
    {
        if (uiContext.CurrentPriorityGridWindowMode == EPriorityWindowMode.Auto)
        {
            FindNext(uiContext, closing)?.WindowContext.OnSelectedField?.Invoke();
        }
    }

    private static bool IsOpen(ItemUiContext uiContext, UIInputNode window)
    {
        foreach (var data in uiContext._windows)
        {
            if (data.Window == window)
            {
                return true;
            }
        }

        return false;
    }

    private static ItemUiContext.WindowData FindNext(ItemUiContext uiContext, UIInputNode closing)
    {
        var windows = uiContext._windows;
        for (var i = windows.Count - 1; i >= 0; i--)
        {
            var window = windows[i].Window;
            if (window is GridWindow or SortingTableWindow && window != closing)
            {
                return windows[i];
            }
        }

        return null;
    }

    // The game shows the open window again after each move, and only a closed window has no context
    private static void Clear(ItemContext itemContext, ItemUiContext uiContext)
    {
        if (_window.WindowContext == null && IsTarget(uiContext))
        {
            uiContext.SetGridWindowSelectedAsTarget(_target, itemContext, false);
        }
    }

    private static bool IsTarget(ItemUiContext uiContext)
    {
        return uiContext.CurrentPriorityGridWindowContextValue?.Pointer == _target.Pointer;
    }

    private static void AddParts(SortingTableWindow window, GridWindow template)
    {
        _window = window;
        _template = template;
        _target = new GridWindowContext();
        _target.add_OnSelectedAsTarget((Action<bool>)SetSelected);
        _header = window._captionPanel.GetComponent<Image>();
        _button = UnityEngine.Object.Instantiate(template._priorityWindowToggle, _header.transform, false);
        _button.transform.SetSiblingIndex(window._closeButton.transform.GetSiblingIndex());
        _border = UnityEngine.Object.Instantiate(template._selectBorder, window.transform, false);
        // The border covers the whole window, title bar and close button included
        _border.raycastTarget = false;
    }

    private static void SetSelected(bool selected)
    {
        _button.SetValueSilently(selected);
        _border.color = selected ? _template._selectBorderColorSelected : _template._selectBorderColorIdle;
        _header.color = selected ? _template._headerBackgroundSelected : _template._headerBackgroundIdle;
    }
}
