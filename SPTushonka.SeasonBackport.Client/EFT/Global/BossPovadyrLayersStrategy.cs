using EFT;
using SPTushonka.SeasonBackport.Povodyr.Brain;
using UnityEngine;

internal sealed class BossPovadyrLayersStrategy : PovadyrBaseLayersStrategy
{
    public BossPovadyrLayersStrategy(BotOwner bot, Vector3 hidePoint, PovadyrSuiteDirector director)
        : base(bot, hidePoint, director.ReleaseSettings)
    {
        Boss = new BossPovadyr(this, director);
        Boss.OnStateChanged += ApplyState;
    }

    public BossPovadyr Boss { get; }

    public override void OnGetHit()
    {
        if (IsReady)
        {
            Boss.OnGetHit();
        }
    }

    protected override void OnJoined()
    {
        Boss.Activate();
    }

    protected override void ManualUpdate()
    {
        Boss.BossLogicUpdate();
    }

    protected override void AddModeLayers()
    {
        Brain.TryAddLayer(POVADYR_RETREAT, new PovadyrRetreatLayer(Bot, Boss), false);
    }

    protected override PovadyrMidDist CreateFightLayer()
    {
        return new PovadyrMidDistBoss(this, Boss, ReleaseSettings);
    }

    protected override void ShowLayers()
    {
        base.ShowLayers();
        Brain.Switch(POVADYR_RETREAT, Boss.State == EBossPovadyrState.Retreat);
    }

    private void ApplyState(EBossPovadyrState state)
    {
        SetHiddenLayer(state is EBossPovadyrState.Hidden or EBossPovadyrState.WaitStage);
    }
}
