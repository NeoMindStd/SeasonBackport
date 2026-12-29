using System;
using System.Collections.Generic;
using Comfort.Common;
using EFT;
using EFT.Interactive;
using SPTushonka.SeasonBackport.Bots.Doors;
using SPTushonka.SeasonBackport.Povodyr;
using SPTushonka.SeasonBackport.Povodyr.Suite;
using UnityEngine;

internal sealed class PovadyrSuiteDirector : IBotDoorInteractFilter
{
    private const string STAGE_EVENT_TOKEN = "PovadyrState";

    private readonly List<PovadyrStage> _stageList = [];
    private readonly List<PovadyrStage> _activeStages = [];
    private readonly List<SuiteBot> _members = [];
    private readonly HashSet<string> _stageEventNames = [];
    private readonly HashSet<string> _handledStageEvents = [];
    private readonly HashSet<SuiteBot> _doorFilterBots = [];
    private readonly Vector3 _hidePoint;
    private readonly PovadyrSuiteRelease _release;
    private readonly PovadyrSuiteRecall _recall;
    private readonly Il2CppSystem.Action<string> _onGlobalEvent;
    private BossPovadyrLayersStrategy _bossStrategy;

    public PovadyrSuiteDirector(BossPovadyrReleaseSettings settings, PovodyrScene scene, GameObject botAreas)
    {
        ReleaseSettings = settings;
        _release = new PovadyrSuiteRelease(this);
        _recall = new PovadyrSuiteRecall(this);
        _hidePoint = SceneObjects.ToVector(scene.HidePoints[0]);
        BuildStages(scene.Stages);
        AddStageEventsWithoutArea(botAreas);

        _onGlobalEvent = (Action<string>)OnGlobalEvent;
        Singleton<GlobalEventDispatcher>.Instance.add_OnEvent(_onGlobalEvent);
    }

    public BossPovadyrReleaseSettings ReleaseSettings { get; }
    public BotsGroup Group { get; private set; }
    public string BossStageEventId { get; private set; }

    public int StageCount
    {
        get { return _stageList.Count; }
    }

    public IReadOnlyList<PovadyrStage> ActiveStages
    {
        get { return _activeStages; }
    }

    public IReadOnlyCollection<string> StageEventNames
    {
        get { return _stageEventNames; }
    }

    public bool BossAlive
    {
        get { return _bossStrategy.Bot != null && !_bossStrategy.Bot.IsDead; }
    }

    public void Dispose()
    {
        Singleton<GlobalEventDispatcher>.Instance?.remove_OnEvent(_onGlobalEvent);
    }

    // A bot gets a new brain when it changes its zone and stays the same member
    public SuiteBot Add(BotOwner bot)
    {
        var member = Find(bot);
        if (member == null)
        {
            member = Create(bot);
            _members.Add(member);
        }

        return member;
    }

    public SuiteBot Find(BotOwner bot)
    {
        return _members.Find(member => member.Bot == bot);
    }

    public bool IsStageHandled(string eventId)
    {
        return _handledStageEvents.Contains(eventId);
    }

    public bool CanInteractWithDoor(BotOwner bot, Door door, NavMeshDoorLink link, EInteractionType interactionType)
    {
        if (Find(bot) is not FollowerPovadyrPhantomLayersStrategy { IsWithBoss: true } phantom)
        {
            return true;
        }

        phantom.EnterHidden();
        return false;
    }

    public List<FollowerPovadyrPhantomLayersStrategy> GetPhantoms()
    {
        return GetAlive<FollowerPovadyrPhantomLayersStrategy>();
    }

    public List<FollowerPovadyrLayersStrategy> GetHelpers()
    {
        return GetAlive<FollowerPovadyrLayersStrategy>();
    }

    public PovadyrStage GetStage(int index)
    {
        return _stageList[index];
    }

    public PovadyrStage FindBossStage()
    {
        return BossStageEventId == null ? null : _stageList.Find(stage => stage.EventId == BossStageEventId);
    }

    public void Tick()
    {
        if (Group == null && !TryStart())
        {
            return;
        }

        foreach (var member in _members)
        {
            if (!member.IsWithBoss && member.IsReady && IsSuiteMember(member))
            {
                member.Join();
            }

            AddDoorFilter(member);

            member.Update();
        }

        if (BossAlive || Group._members.Count > 0)
        {
            _recall.Tick();
            _release.TickMaintain();
        }
    }

    private void AddDoorFilter(SuiteBot member)
    {
        if (member is FollowerPovadyrPhantomLayersStrategy { IsWithBoss: true, IsReady: true } && _doorFilterBots.Add(member))
        {
            DoorOpenerState.Get(member.Bot.DoorOpener).AddInteractFilter(this);
        }
    }

    private void BuildStages(SceneStage[] stages)
    {
        var overrides = ReleaseSettings.ParseStageOverrides();
        foreach (var data in stages)
        {
            var stage = new PovadyrStage(data);
            Array.Find(overrides, change => change.EventId == data.EventId)?.ApplyTo(stage);

            var raise = new AIPlaceLogicPovadyrStageRaise(data.EventId);
            foreach (var path in data.Triggers)
            {
                var place = GameObject.Find($"/{path}");
                if (place != null)
                {
                    var info = place.GetComponent<AIPlaceInfo>();
                    stage.AddTrigger(info);
                    raise.Init(info);
                    _stageEventNames.Add(data.EventId);
                }
            }

            _stageList.Add(stage);
        }
    }

    // The top floor raises an event of its own and has no area to fight in
    private void AddStageEventsWithoutArea(GameObject botAreas)
    {
        foreach (var raise in botAreas.GetComponentsInChildren<AIPlaceLogicEventRaise>(true))
        {
            if (raise.EventName.Contains(STAGE_EVENT_TOKEN, StringComparison.Ordinal))
            {
                _stageEventNames.Add(raise.EventName);
            }
        }
    }

    private bool TryStart()
    {
        if (_bossStrategy == null || !_bossStrategy.IsReady)
        {
            return false;
        }

        Group = _bossStrategy.Bot.BotsGroup;
        _bossStrategy.Join();
        if (_handledStageEvents.Count > 0)
        {
            _bossStrategy.Boss.OnStageActivated(BossStageEventId != null);
        }

        return true;
    }

    private bool IsSuiteMember(SuiteBot member)
    {
        return member.Zone == _bossStrategy.Zone && member.Bot.BotsGroup == Group;
    }

    private SuiteBot Create(BotOwner bot)
    {
        switch (bot.Profile.Info.Settings.Role)
        {
            case PovodyrRoles.Boss:
                _bossStrategy = new BossPovadyrLayersStrategy(bot, _hidePoint, this);
                return _bossStrategy;
            case PovodyrRoles.Phantom:
                return new FollowerPovadyrPhantomLayersStrategy(bot, _hidePoint, ReleaseSettings);
            default:
                return new FollowerPovadyrLayersStrategy(bot, _hidePoint, ReleaseSettings);
        }
    }

    private List<T> GetAlive<T>()
        where T : SuiteBot
    {
        List<T> alive = [];
        foreach (var member in _members)
        {
            if (member is T match && match.IsWithBoss && match.IsReady)
            {
                alive.Add(match);
            }
        }

        return alive;
    }

    private void OnGlobalEvent(string id)
    {
        if (_bossStrategy == null || !id.Contains(STAGE_EVENT_TOKEN, StringComparison.Ordinal) || !_handledStageEvents.Add(id))
        {
            return;
        }

        var stage = _stageList.Find(known => known.EventId == id);
        if (stage != null)
        {
            _activeStages.Add(stage);
        }

        var isBossStageBound = BossStageEventId == null && stage != null && stage.BossDoFight;
        if (isBossStageBound)
        {
            BossStageEventId = id;
        }

        _release.OnStageActivated();
        if (Group != null)
        {
            _bossStrategy.Boss.OnStageActivated(isBossStageBound);
        }
    }
}
