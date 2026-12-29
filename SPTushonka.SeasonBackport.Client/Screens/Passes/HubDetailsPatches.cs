using System.Reflection;
using EFT;
using EFT.Quests;
using EFT.SeasonBP;
using EFT.UI;
using EFT.UI.Seasons;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;
using UnityEngine.UI;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class RewardTileStatePatch : ModulePatch
{
    // All reward tiles share this body
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SeasonalRewardView<BattlePassReward>), nameof(SeasonalRewardView<BattlePassReward>.SetState));
    }

    [PatchPostfix]
    public static void PatchPostfix(Component __instance, bool selected)
    {
        RewardTiles.SetSelected(__instance, selected);
    }
}

public class RewardTileStatusPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattleBassRewardView), nameof(BattleBassRewardView.UpdateStatus));
    }

    [PatchPostfix]
    public static void PatchPostfix(BattleBassRewardView __instance)
    {
        RewardTiles.ShowClaimed(__instance);
    }
}

public class PageSoundPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassRewardPageControlsView), nameof(BattlePassRewardPageControlsView.SetPage));
    }

    [PatchPrefix]
    public static void PatchPrefix(BattlePassRewardPageControlsView __instance, IBattlePassPage page)
    {
        var current = __instance._currentPage;
        if (current != null && current.Pointer != page.Pointer)
        {
            PassSounds.Play(EUISoundType.SeasonPageTurnButtonClick);
        }
    }
}

public class RewardsBackgroundPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SeasonsSeasonRewardsTab), nameof(SeasonsSeasonRewardsTab.UpdateInfoCaption));
    }

    [PatchPostfix]
    public static void PatchPostfix(SeasonsSeasonRewardsTab __instance)
    {
        var normal = PrefabLinks.Find<Component>(__instance, "_backgroundNormal");
        if (normal == null)
        {
            return;
        }

        var waiting = HasWaitingReward(__instance._context);
        normal.gameObject.SetActive(!waiting);
        PrefabLinks.Find<Component>(__instance, "_backgroundActiveReward").gameObject.SetActive(waiting);
    }

    private static bool HasWaitingReward(SeasonsHubScreen.SeasonsHubScreenController context)
    {
        if (context.Session.GameMode != EGameMode.PvpSeason)
        {
            return false;
        }

        foreach (var reward in context.SeasonalRewardController.SeasonalRewards.List)
        {
            if (reward.QuestStatus == EQuestStatus.AvailableForFinish)
            {
                return true;
            }
        }

        return false;
    }
}

public class RewardsCaptionPatch : ModulePatch
{
    private const string NotSeasonalKey = "SeasonalRewards/Infotext/NotSeasonal";

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SeasonsSeasonRewardsTab), nameof(SeasonsSeasonRewardsTab.UpdateInfoCaption));
    }

    // The game writes this text in red
    [PatchPostfix]
    public static void PatchPostfix(SeasonsSeasonRewardsTab __instance)
    {
        if (__instance._context.Session.GameMode != EGameMode.PvpSeason)
        {
            __instance._infoCaptionLabel.SetText(NotSeasonalKey.Localized());
        }
    }
}

public class ModifiersScrollPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SeasonalModifiersList), nameof(SeasonalModifiersList.Show));
    }

    [PatchPostfix]
    public static void PatchPostfix(SeasonalModifiersList __instance)
    {
        var scroll = PrefabLinks.Find<ScrollRect>(__instance, "_personalScroll");
        if (scroll != null)
        {
            scroll.StopMovement();
            scroll.content.anchoredPosition = Vector2.zero;
        }
    }
}
