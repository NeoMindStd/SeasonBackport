using EFT;
using SPTushonka.SeasonBackport.Povodyr.Brain;
using SPTushonka.SeasonBackport.Povodyr.Suite;
using UnityEngine;

internal abstract class PovadyrBaseLayersStrategy(BotOwner bot, Vector3 hidePoint, BossPovadyrReleaseSettings settings)
    : SuiteBot(bot, hidePoint)
{
    protected const int POVADYR_RETREAT = 21;

    private const int PATROL_LOGIC = 2;
    private const int TARGET = 3;
    private const int MID_DIST = 6;
    private const int CloseDistance = 7;
    private const int Ambush = 17;
    private const int FIGHT_REQUEST = 18;
    private const int ROOMS = 19;
    private const int POVADYR_HIDDEN = 20;

    private bool _hiddenLayerOn;

    protected BossPovadyrReleaseSettings ReleaseSettings { get; } = settings;
    protected BaseBrain Brain { get; private set; }

    public override void SetBrain(BaseBrain brain)
    {
        Brain = brain;
        InjectedLayers.Register();

        var tracker = brain._layers[MID_DIST].Cast<WedgeMidDist>()._distTracker;
        foreach (var index in (int[])[PATROL_LOGIC, TARGET, MID_DIST, CloseDistance, Ambush, FIGHT_REQUEST])
        {
            brain.Discard(index);
        }

        brain.TryAddLayer(POVADYR_HIDDEN, new PovadyrHiddenLayer(Bot), false);
        AddModeLayers();
        brain.TryAddLayer(FIGHT_REQUEST, new PovadyrFightRequest(this), true);
        if (Zone.NameZone.Contains("Rooms"))
        {
            brain.TryAddLayer(ROOMS, new PovadyrRooms(Bot, tracker), true);
        }
        else
        {
            brain.TryAddLayer(MID_DIST, CreateFightLayer(), true);
        }

        brain.TryAddLayer(TARGET, new PovadyrTargetLayer(Bot), true);
        brain.TryAddLayer(PATROL_LOGIC, new PovadyrHoldPositionLayer(Bot), true);
        ShowLayers();
    }

    protected virtual void AddModeLayers() { }

    protected virtual PovadyrMidDist CreateFightLayer()
    {
        return new PovadyrMidDist(this, ReleaseSettings);
    }

    protected virtual void ShowLayers()
    {
        Brain.Switch(POVADYR_HIDDEN, _hiddenLayerOn);
    }

    protected void SetHiddenLayer(bool isOn)
    {
        _hiddenLayerOn = isOn;
        ShowLayers();
    }
}
