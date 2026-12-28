using EFT;
using SPTushonka.SeasonBackport.Povodyr.Brain;
using SPTushonka.SeasonBackport.Povodyr.Suite;
using UnityEngine;

internal sealed class BossPovadyrRetreat(BossPovadyr boss, BotOwner bot, BossPovadyrReleaseSettings settings)
{
    private const float TELEPORT_CHECK_SEC = 1f;
    private const float TELEPORT_NO_SHOOT_SEC = 3f;
    private const float TELEPORT_NO_HIT_SEC = 3f;
    private const int TELEPORT_UNSEEN_CHECKS_WITH_DIST = 3;
    private const int TELEPORT_UNSEEN_CHECKS_IGNORE_DIST = 5;
    private const int MaxSearchFails = 2;

    private float _startedAt;
    private float _nextTeleportCheckAt;
    private int _searchFailCount;
    private int _unseenChecks;
    private TeleportCheck _lastCheck;

    public bool IsTeleportReady
    {
        get { return _lastCheck == TeleportCheck.Ready; }
    }

    private bool IsTimeReady
    {
        get { return Time.time - _startedAt >= settings.RetreatTeleportMinSec; }
    }

    public void OnEnter()
    {
        _searchFailCount = 0;
        _startedAt = Time.time;
        ResetTeleportChecks();
    }

    public void OnExit()
    {
        ResetTeleportChecks();
    }

    public bool RegisterSearchFail()
    {
        _searchFailCount++;
        return _searchFailCount >= MaxSearchFails;
    }

    public TeleportCheck CheckTeleport()
    {
        if (boss.State == EBossPovadyrState.Retreat && !IsTeleportReady && Time.time >= _nextTeleportCheckAt)
        {
            _nextTeleportCheckAt = Time.time + TELEPORT_CHECK_SEC;
            _lastCheck = GetTeleportCondition();
        }

        return _lastCheck;
    }

    private void ResetTeleportChecks()
    {
        _nextTeleportCheckAt = 0f;
        _unseenChecks = 0;
        _lastCheck = TeleportCheck.NotYet;
    }

    private TeleportCheck GetTeleportCondition()
    {
        if (
            !IsTimeReady
            || bot.ShootData.Shooting
            || Time.time - bot.ShootData.LastTriggerPressd < TELEPORT_NO_SHOOT_SEC
            || Time.time - bot.Memory.LastTimeHit < TELEPORT_NO_HIT_SEC
        )
        {
            return TeleportCheck.NotYet;
        }

        if (boss.IsSeenByEnemies())
        {
            _unseenChecks = 0;
            return TeleportCheck.NotYet;
        }

        _unseenChecks++;
        if (_unseenChecks < TELEPORT_UNSEEN_CHECKS_WITH_DIST)
        {
            return TeleportCheck.Counting;
        }

        var isTargetClose =
            bot.TryGetTargetPosition(out var target)
            && Vector3.Distance(bot.Position, target) < BossPovadyrStableSettings.RetreatTeleportMinTargetDist;
        return isTargetClose && _unseenChecks < TELEPORT_UNSEEN_CHECKS_IGNORE_DIST ? TeleportCheck.TargetTooClose : TeleportCheck.Ready;
    }
}
