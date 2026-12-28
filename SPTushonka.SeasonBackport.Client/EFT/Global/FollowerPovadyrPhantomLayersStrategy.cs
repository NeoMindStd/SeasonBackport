using EFT;
using UnityEngine;

internal sealed class FollowerPovadyrPhantomLayersStrategy(BotOwner bot, Vector3 hidePoint, BossPovadyrReleaseSettings settings)
    : PovadyrBaseLayersStrategy(bot, hidePoint, settings)
{
    private const float DISSOLVE_HIDE_DELAY_SEC = 1f;
    private const float HIT_HIDE_DELAY_SEC = 0.2f;

    private float? _fightStartedAt;
    private float? _releaseAttemptAt;
    private float? _dissolveHideAt;
    private float? _hitHideAt;

    public EPovadyrPhantomState State { get; private set; } = EPovadyrPhantomState.Fight;

    public bool IsWaiting
    {
        get { return State == EPovadyrPhantomState.Hidden; }
    }

    public float FightDurationSec
    {
        get { return !IsWaiting && _fightStartedAt.HasValue ? Time.time - _fightStartedAt.Value : 0f; }
    }

    public void MarkReleaseAttempt()
    {
        _releaseAttemptAt ??= Time.time;
    }

    public bool EnterFight(PovadyrStage stage)
    {
        if (IsWaiting && !TeleportToFight(stage))
        {
            return false;
        }

        if (IsWaiting)
        {
            State = EPovadyrPhantomState.Fight;
            _fightStartedAt = Time.time;
            SetHiddenLayer(false);
        }

        _releaseAttemptAt = null;
        return true;
    }

    public void TryRecallToHide()
    {
        if (!IsWaiting)
        {
            BeginDissolveHide();
        }
    }

    public void EnterHidden()
    {
        _dissolveHideAt = null;
        _hitHideAt = null;
        if (!TeleportToHide())
        {
            StayFight();
            return;
        }

        State = EPovadyrPhantomState.Hidden;
        _fightStartedAt = null;
        _releaseAttemptAt = null;
        SetHiddenLayer(true);
    }

    public override void OnGetHit()
    {
        if (IsWithBoss && !IsWaiting)
        {
            _hitHideAt ??= Time.time + HIT_HIDE_DELAY_SEC;
        }
    }

    protected override void OnJoined()
    {
        Bot.GetPlayer.ActiveHealthController.SetDamageCoeff(0f);
        EnterHidden();
    }

    protected override void ManualUpdate()
    {
        if (Time.time >= _hitHideAt)
        {
            OnHitHideTask();
        }
        else if (!_dissolveHideAt.HasValue)
        {
            TickLifetimeAndEngageFail();
        }
        else if (Time.time >= _dissolveHideAt)
        {
            EnterHidden();
        }
    }

    private void OnHitHideTask()
    {
        _hitHideAt = null;
        if (!IsWaiting)
        {
            EnterHidden();
        }
    }

    private void TickLifetimeAndEngageFail()
    {
        var isOver = IsWaiting
            ? Time.time - _releaseAttemptAt >= BossPovadyrStableSettings.PhantomEngageFailSec
            : ReleaseSettings.PhantomLifetimeSec > 0f && FightDurationSec >= ReleaseSettings.PhantomLifetimeSec;
        if (isOver)
        {
            BeginDissolveHide();
        }
    }

    private void BeginDissolveHide()
    {
        if (_dissolveHideAt.HasValue)
        {
            return;
        }

        PlayDissolve();
        SetHiddenLayer(true);
        _dissolveHideAt = Time.time + DISSOLVE_HIDE_DELAY_SEC;
    }

    private void StayFight()
    {
        State = EPovadyrPhantomState.Fight;
        SetHiddenLayer(false);
    }

    private bool TeleportToFight(PovadyrStage stage)
    {
        return PovadyrPhantomTeleport.TryPick(Bot, stage, ReleaseSettings, out var position) && TeleportToFight(position);
    }
}
