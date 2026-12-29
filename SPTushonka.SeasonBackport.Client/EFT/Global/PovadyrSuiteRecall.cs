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

        foreach (var member in director.Members)
        {
            if (!member.IsActive || !stage.Area.Contains(member.Bot.Position))
            {
                continue;
            }

            if (
                member is FollowerPovadyrPhantomLayersStrategy phantom
                && phantom.FightDurationSec >= BossPovadyrStableSettings.EmptyAreaRecallSec
            )
            {
                phantom.TryRecallToHide();
            }
            else if (
                member is FollowerPovadyrLayersStrategy follower
                && follower.ReleasedFightDurationSec >= BossPovadyrStableSettings.EmptyAreaRecallSec
            )
            {
                follower.TryRecallToHide();
            }
        }
    }
}
