using EFT;
using SPTushonka.SeasonBackport.Povodyr.Brain;
using UnityEngine;

internal sealed class PovadyrApproachCheck(BotOwner bot, BossPovadyrReleaseSettings settings)
{
    private const float CHECK_INTERVAL_SEC = 1f;
    private const float ALLOWED_RECHECK_SEC = 5f;
    private const float UNSEEN_MAX_SEC = 10f;

    private float _nextCheckAt;

    public bool CanAttack { get; private set; }

    public void Update()
    {
        if (Time.time < _nextCheckAt)
        {
            return;
        }

        CanAttack = IsEnemyWaiting() && Random.value < settings.BossApproachChance;
        _nextCheckAt = Time.time + (CanAttack ? ALLOWED_RECHECK_SEC : CHECK_INTERVAL_SEC);
    }

    private bool IsEnemyWaiting()
    {
        var enemy = bot.Memory.GoalEnemy;
        return enemy != null
            && enemy.UnseenSeconds >= settings.BossApproachUnseenMinSec
            && enemy.UnseenSeconds <= UNSEEN_MAX_SEC
            && enemy.Distance >= settings.BossApproachMinEnemyDist
            && enemy.Distance <= settings.BossApproachMaxEnemyDist;
    }
}
