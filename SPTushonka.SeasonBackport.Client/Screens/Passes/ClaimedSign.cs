using System;
using DG.Tweening;
using EFT.SeasonBP;
using EFT.UI.Seasons;
using SPTushonka.SeasonBackport.Screens.Prefabs;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class ClaimedSign
{
    private const float FadeDelay = 1.2f;
    private const float FadeDuration = 0.2f;

    // The reward window waits this long before it fades in the reward name
    private const float WindowDelay = 1.6f;
    private const float WindowFadeDuration = 0.25f;
    private const float WindowScaleDuration = 0.3f;
    private const float WindowStartScale = 1.15f;

    private static BattlePassReward _reward;
    private static bool _wasClaimed;
    private static bool _isShowing;
    private static bool _isAnimated;
    private static Tween _tween;
    private static Tween _windowTween;

    public static void Begin(BattlePassReward reward)
    {
        _isShowing = true;
        _isAnimated = _reward != null && _reward.Pointer == reward.Pointer && !_wasClaimed && reward.Claimed;
        _reward = reward;
        _wasClaimed = reward.Claimed;
    }

    public static void End()
    {
        _isShowing = false;
    }

    public static void Update(BattlePassRewardRequirementsView view, BattlePassReward reward)
    {
        var sign = reward.Claimed ? PrefabLinks.Find<CanvasGroup>(view, "_claimedSignGroup") : null;
        if (sign == null)
        {
            return;
        }

        _tween?.Kill();
        _tween = null;
        if (_isShowing && !_isAnimated)
        {
            sign.alpha = 1f;
            return;
        }

        sign.alpha = 0f;
        _tween = sign.DOFade(1f, FadeDuration).SetDelay(FadeDelay).SetEase(Ease.OutQuad);
    }

    public static void ShowInWindow(BattlePassRewardReceivedPanel panel)
    {
        var sign = PrefabLinks.Find<CanvasGroup>(panel, "_claimedSignGroup");
        var image = PrefabLinks.Find<RectTransform>(panel, "_claimedSignImage");
        if (sign == null || image == null)
        {
            return;
        }

        StopInWindow();
        sign.alpha = 0f;
        image.localScale = Vector3.one * WindowStartScale;
        _windowTween = DOTween
            .Sequence()
            .AppendCallback(new Action(PassSounds.PlayRewardStamp))
            .Append(sign.DOFade(1f, WindowFadeDuration).SetEase(Ease.OutQuad))
            .Join(image.DOScale(1f, WindowScaleDuration).SetEase(Ease.OutQuad))
            .PrependInterval(WindowDelay);
    }

    public static void StopInWindow()
    {
        _windowTween?.Kill();
        _windowTween = null;
    }
}
