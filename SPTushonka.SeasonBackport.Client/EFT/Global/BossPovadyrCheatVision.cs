using Comfort.Common;
using EFT;
using UnityEngine;

internal sealed class BossPovadyrCheatVision(BotOwner bot)
{
    private const float DURATION_SEC = 15f;
    private const float INTERVAL_SEC = 2f;

    private float _activeUntil;
    private float _nextRevealAt;

    public void Start()
    {
        RevealAllEnemies();
        _activeUntil = Time.time + DURATION_SEC;
    }

    public void Update(bool isFighting)
    {
        if (!isFighting)
        {
            _activeUntil = 0f;
        }
        else if (Time.time < _activeUntil && Time.time >= _nextRevealAt)
        {
            RevealAllEnemies();
        }
    }

    private void RevealAllEnemies()
    {
        _nextRevealAt = Time.time + INTERVAL_SEC;
        var group = bot.BotsGroup;
        foreach (var player in Singleton<GameWorld>.Instance.AllAlivePlayersList)
        {
            if (AIPlaceInfoPovadyrPhantom.IsPovadyrEnemy(player) && group.IsEnemy(player))
            {
                group.SetEnemyPos(player, player.Position, EEnemyPartVisibleType.Sence);
            }
        }
    }
}
