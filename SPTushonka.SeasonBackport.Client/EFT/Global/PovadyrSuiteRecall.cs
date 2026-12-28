using UnityEngine;

internal sealed class PovadyrSuiteRecall(PovadyrSuiteDirector director)
{
    private const float STAGE_CHECK_PERIOD_SEC = 1f;

    private float _nextCheckAt;
    private int _nextStageIndex;

    public void Tick()
    {
        if (Time.time < _nextCheckAt)
        {
            return;
        }

        _nextCheckAt = Time.time + STAGE_CHECK_PERIOD_SEC / director.StageCount;
        var stage = director.GetStage(_nextStageIndex);
        _nextStageIndex = (_nextStageIndex + 1) % director.StageCount;
        if (stage.HasEnemies)
        {
            return;
        }

        foreach (var phantom in director.GetPhantoms())
        {
            if (phantom.FightDurationSec >= BossPovadyrStableSettings.EmptyAreaRecallSec && stage.Area.Contains(phantom.Bot.Position))
            {
                phantom.TryRecallToHide();
            }
        }

        foreach (var follower in director.GetHelpers())
        {
            if (
                follower.ReleasedFightDurationSec >= BossPovadyrStableSettings.EmptyAreaRecallSec
                && stage.Area.Contains(follower.Bot.Position)
            )
            {
                follower.TryRecallToHide();
            }
        }
    }
}
