using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.Communications;
using EFT.InventoryLogic;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.SeasonBackport.MultiSelect;
using UnityEngine;

namespace EFT.UI;

public static class MultiSelectDiscard
{
    private const float AcceptDelay = 3f;

    private static MessageWindow _window;
    private static string _question;
    private static float _acceptTime;
    private static int _shownSeconds;
    private static bool _running;

    public static bool TryDiscard(ItemUiContext uiContext, Item clicked)
    {
        if (InGameStatus.InRaid || !MultiSelectSelection.IsPack(clicked))
        {
            return false;
        }

        if (!_running)
        {
            _ = DiscardAsync(uiContext, clicked);
        }

        return true;
    }

    public static bool IsBlocked(BaseMessageWindow window)
    {
        return _window != null && window.IsSame(_window);
    }

    public static void Update()
    {
        if (_window == null)
        {
            return;
        }

        ShowSeconds(Mathf.CeilToInt(Mathf.Max(_acceptTime - Time.unscaledTime, 0f)));
        if (_shownSeconds == 0)
        {
            _window.SetAcceptActive(true);
            _window = null;
        }
    }

    private static void ShowSeconds(int seconds)
    {
        if (_shownSeconds != seconds)
        {
            _shownSeconds = seconds;
            _window._message.text = seconds > 0 ? $"{_question}\n\n{seconds}{"sec".Localized()}" : _question;
        }
    }

    private static async Task DiscardAsync(ItemUiContext uiContext, Item clicked)
    {
        _running = true;
        try
        {
            var controller = uiContext._itemController;
            var entries = MultiSelectSelection.GetMovable(clicked);
            List<Item> items = [];
            foreach (var entry in entries)
            {
                if (controller.CanThrow(entry.Item))
                {
                    items.Add(entry.Item);
                }
            }

            if (items.Count == 0)
            {
                ShowReason(uiContext, entries[0]);
                return;
            }

            var revision = MultiSelectSelection.Revision;
            if (!await ConfirmAsync(uiContext, controller, items))
            {
                return;
            }

            if (
                !ItemMultiSelectController.IsAvailable
                || revision != MultiSelectSelection.Revision
                || !controller.IsSame(uiContext._itemController)
            )
            {
                return;
            }

            MultiSelectSelection.Clear();
            foreach (var item in items)
            {
                if (controller.CanThrow(item))
                {
                    await ThrowAsync(uiContext, controller, item);
                }
            }
        }
        catch (Exception exception)
        {
            MultiSelectFeature.Log.LogError(exception);
        }
        finally
        {
            _running = false;
            _window = null;
        }
    }

    private static void ShowReason(ItemUiContext uiContext, SelectedItem entry)
    {
        var context = entry.CreateContext();
        var result = uiContext.GetItemContextInteractions(context).IsInteractionAvailable(EItemInfoButton.Discard);
        context.Dispose();
        if (!result.Succeed && !string.IsNullOrEmpty(result.Error))
        {
            NotificationManager.DisplaySingletonWarningNotification(result.Error.Localized());
        }
    }

    private static Task<bool> ConfirmAsync(ItemUiContext uiContext, ItemController controller, List<Item> items)
    {
        if (items.Count == 1)
        {
            var name = controller.Examined(items[0]) ? items[0].ShortName : "Unknown item";
            var question = string.Format("Are you sure you want to destroy {0}?".Localized(), name.Localized());
            return uiContext.ShowMessageWindow(out _, question).AsManaged();
        }

        _question = MultiSelectTexts.Format(MultiSelectTexts.Destroy, MultiSelectTexts.Highlight(items.Count));
        var answer = uiContext.ShowMessageWindow(out _, _question).AsManaged();
        _window = uiContext._messageWindow;
        _window.SetAcceptActive(false);
        _acceptTime = Time.unscaledTime + AcceptDelay;
        _shownSeconds = 0;
        return answer;
    }

    private static async Task ThrowAsync(ItemUiContext uiContext, ItemController controller, Item item)
    {
        System.Threading.Tasks.TaskCompletionSource done = new();
        Callback callback = (Action<IResult>)(_ => done.TrySetResult());
        var attempt = controller.TryThrowItem(item, callback, true);
        if (attempt.Failed)
        {
            if (attempt.Error is not DiscardLimitsReachedError limitError)
            {
                return;
            }

            var text = DiscardLimitsReachedError.GetFullLocalizedDescription(limitError.LimitedItems);
            if (!await uiContext.ShowScrolledMessageWindow(out _, text, null, true).AsManaged())
            {
                return;
            }

            controller.ThrowItem(item, false, callback);
        }

        await done.Task;
    }
}
