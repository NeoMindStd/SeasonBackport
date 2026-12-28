using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using EFT.UI.BattleTimer;
using EVisitedStatus = EFT.UI.BattleTimer.ExitTimerPanel.EVisitedStatus;

namespace SPTushonka.SeasonBackport.Screens.Raid;

/// <summary>
///     Lines and discount under an exit in the exit list
/// </summary>
internal static class ExitTips
{
    private static readonly List<string> Lines = new(4);

    public static void Show(ExitTimerPanel panel)
    {
        var point = panel._point;
        if (point == null)
        {
            return;
        }

        var player = Singleton<GameWorld>.Instantiated ? Singleton<GameWorld>.Instance.GetAlivePlayerByProfileID(panel._profileId) : null;
        var hasRequirements = panel._visited == EVisitedStatus.Visited && point.Requirements is { Length: > 0 };
        if (panel._discountStats != null)
        {
            panel._discountStats.SetActive(hasRequirements && ShowsDiscount(panel, point, player));
        }

        Lines.Clear();
        if (hasRequirements)
        {
            Fill(point, player, panel._profileId);
        }

        panel._itemsObject.SetActive(Lines.Count > 0);
        if (Lines.Count > 0)
        {
            panel._itemsToBringLabel.text = string.Join('\n', Lines);
        }
    }

    private static bool ShowsDiscount(ExitTimerPanel panel, ExfiltrationPoint point, Player player)
    {
        var hasTransfer = false;
        var isUnmet = false;
        foreach (var requirement in point.Requirements)
        {
            if (requirement == null)
            {
                continue;
            }

            hasTransfer |= requirement.Requirement == ERequirementState.TransferItem;
            isUnmet |= requirement.TryCast<TimerRequirement>() == null && (player == null || !requirement.Met(player, point));
        }

        if (!hasTransfer || !isUnmet || IsTimerVisible(panel, point))
        {
            return false;
        }

        var discount = panel.GetTotalDiscount(panel._profileId);
        panel._totalDiscount.SetText("{0:1}%", discount);
        panel._fencerRep.SetText("{0:2}", point.FenceRep);
        return !Utils.ApproxEquals(discount, 0f) && !panel._isSecretExitTimer && !point._strictExfiltrationPrice;
    }

    private static bool IsTimerVisible(ExitTimerPanel panel, ExfiltrationPoint point)
    {
        return point.Settings.Chance < 100f && panel._visited != EVisitedStatus.Visited
            || point.Settings.MaxTime > 0f
            || panel._startingDateTime > DateTimeExtensions.UtcNow
            || panel.HasTimerRequirement();
    }

    private static void Fill(ExfiltrationPoint point, Player player, string profileId)
    {
        if (HasWorldEventTip(point))
        {
            Lines.Add(point._currentTip.Localized());
            return;
        }

        foreach (var requirement in point.Requirements)
        {
            if (requirement == null || (player != null && requirement.Met(player, point)))
            {
                continue;
            }

            var tip = requirement.GetLocalizedTip(profileId);
            if (!string.IsNullOrEmpty(tip))
            {
                Lines.Add(tip);
            }
        }
    }

    private static bool HasWorldEventTip(ExfiltrationPoint point)
    {
        if (string.IsNullOrEmpty(point._currentTip))
        {
            return false;
        }

        foreach (var requirement in point.Requirements)
        {
            if (requirement?.TryCast<WorldEventRequirement>() != null)
            {
                return true;
            }
        }

        return false;
    }
}
