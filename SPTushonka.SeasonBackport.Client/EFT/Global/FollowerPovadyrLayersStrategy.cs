using EFT;
using UnityEngine;

internal sealed class FollowerPovadyrLayersStrategy(BotOwner bot, Vector3 hidePoint, BossPovadyrReleaseSettings settings)
    : PovadyrBaseLayersStrategy(bot, hidePoint, settings)
{
    private const float DISSOLVE_HIDE_DELAY_SEC = 1f;

    private bool _released;
    private float _releasedFightAt;
    private float? _dissolveHideAt;

    public bool IsAvailableForRelease
    {
        get { return !_released; }
    }

    public float ReleasedFightDurationSec
    {
        get { return _released ? Time.time - _releasedFightAt : 0f; }
    }

    public bool TryReleaseAsHelper(PovadyrStage stage)
    {
        if (_released || !PovadyrPhantomTeleport.TryPick(Bot, stage, ReleaseSettings, out var position) || !TeleportToFight(position))
        {
            return false;
        }

        _released = true;
        _releasedFightAt = Time.time;
        SetHiddenLayer(false);
        return true;
    }

    public void TryRecallToHide()
    {
        if (!_released || _dissolveHideAt.HasValue)
        {
            return;
        }

        PlayDissolve();
        SetHiddenLayer(true);
        _dissolveHideAt = Time.time + DISSOLVE_HIDE_DELAY_SEC;
    }

    protected override void OnJoined()
    {
        SetHiddenLayer(true);
        TeleportToHide();
    }

    protected override void ManualUpdate()
    {
        if (Time.time >= _dissolveHideAt)
        {
            FinishRecallToHide();
        }
    }

    private void FinishRecallToHide()
    {
        _dissolveHideAt = null;
        if (TeleportToHide())
        {
            _released = false;
        }
        else
        {
            SetHiddenLayer(false);
        }
    }
}
