using System;
using System.Collections.Generic;
using EFT;
using EFT.Interactive;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using UnityEngine;
using UnityEngine.AI;

namespace SPTushonka.SeasonBackport.Bots.Doors;

internal sealed partial class DoorOpenerState(BotDoorOpener opener)
{
    private const float MAX_DIST_SQR = 4f;
    private const float CHECK_RUN_DIST_SQR = 27.039997f;
    private const float FORGET_DIST_SQR = 108.15999f;
    private const float INTERACT_PERIOD_BREACH = 2.7f;
    private const float OPEN_DIST_SQR = 16f;
    private const float PERIOD_DOOR_OPEN = 3f;
    private const float PERIOD_FOR_DOOR_FORCED_STAY_OPENED_AFTER_OPEN_BY_BOT = 15f;
    private const float STOP_SPRINT_DIST = 5.2f;
    private const float STOP_SPRINT_DIST_SQR = 27.039997f;
    private const float STOP_SPRINT_PERIOD = 4f;
    private const float DIST_TO_INTERACT = 0.3f;
    private const float DIST_SQR_TO_INTERACT = 0.09f;
    private const float PASS_CHECK_PATH_LENGTH = 2f;
    private const float MAX_DIST = 2f;
    private const float SEARCH_PERIOD_MAX = 1.5f;
    private const float SEARCH_PERIOD_NEAR = 0.25f;
    private const float SEARCH_PERIOD_NEAR_SPRINT = 0.1f;
    private const float SEARCH_MAX_BOT_SPEED = 6f;
    private const float SAME_FLOOR_DELTA_Y = 0.6f;
    private const float BOT_RADIUS = 0.35f;
    private const float OWN_DOOR_IGNORE_SEC = 5f;
    private const float WAIT_DOOR_PAUSE = 0.3f;
    private const float INTERACTING_END_GRACE = 2f;
    private const float MAX_INTERACT_SHIFT = 1f;
    private const float INTERACT_SAMPLE_DIST = 1.5f;
    private const float WANT_PASS_CHECK_PERIOD = 1.5f;
    private const float STUCK_PERIOD = 1f;
    private const float INTERACT_COOLDOWN = 1f;
    private const float RUN_ANGLE_COS = 0.9396926f;

    private static readonly Dictionary<IntPtr, DoorOpenerState> _all = [];

    private readonly BotOwner _owner = opener._owner;
    private readonly DoorSurroundings _surroundings = new(opener._owner);
    private readonly DoorPathCheck _path = new(opener._owner);
    private readonly int _ownerId = opener._owner.Id;
    private readonly List<IBotDoorInteractFilter> _interactFilters = [];

    private DoorLinkState _currentDoorLink;
    private Door _lastInteractingDoor;
    private DoorLinkState[] _lastSearchLinks;
    private Vector3 _interactPosition;
    private bool? _breachRoll;
    private float _runBlockedUntil;
    private float _traversingEnd;
    private float _searchCloseDoorTime;
    private float _comeToDoorLast;
    private float _nextWaitInteractedDoor;
    private float _lastInteractTime = -1f;
    private float _bestSDistToInteractPosition;
    private float _bestSDistTime;
    private float _nextWantPassCheck;

    private DoorLinkState _interactCacheLink;
    private EBotDoorAction _interactCacheAction;
    private Vector3 _interactCacheBase;
    private Vector3 _interactCachePos;

    public static float FrameTime { get; set; }

    public EBotDoorPhase Phase { get; private set; }
    public EBotDoorAction Action { get; private set; }
    public EBotDoorDecisionReason LastReason { get; private set; }

    public bool IsRetreatBlocked { get; set; }
    public float MoveBlockedUntil { get; set; }

    private bool IsInteracting
    {
        get { return Phase is EBotDoorPhase.Interacting or EBotDoorPhase.Entering; }
    }

    private bool HaveValidCurrentDoor
    {
        get { return _currentDoorLink != null && _currentDoorLink.HasDoor; }
    }

    private bool IsCurrentDoorBusy
    {
        get { return HaveValidCurrentDoor && _currentDoorLink.IsDoorMoving; }
    }

    private bool IsWaitingForBusyDoor
    {
        get
        {
            return IsCurrentDoorBusy && !IsMyInteractingDoor(_currentDoorLink) && _path.Crosses(_currentDoorLink, PASS_CHECK_PATH_LENGTH);
        }
    }

    public static DoorOpenerState Get(BotDoorOpener opener)
    {
        if (!_all.TryGetValue(opener.Pointer, out var state))
        {
            state = new DoorOpenerState(opener);
            _all.Add(opener.Pointer, state);
        }

        return state;
    }

    public static void Remove(BotDoorOpener opener)
    {
        if (_all.Remove(opener.Pointer, out var state))
        {
            state.UnwatchDoor();
        }
    }

    public static void Clear()
    {
        _all.Clear();
    }

    public void AddInteractFilter(IBotDoorInteractFilter filter)
    {
        if (!_interactFilters.Contains(filter))
        {
            _interactFilters.Add(filter);
        }
    }

    public void ManualUpdate()
    {
        CheckStuckPhases();
        var links = _surroundings.Links;
        if (links.Length > 0 || InDoorSwingArea || _inMovingDoorSwingArea)
        {
            UpdateDoorSwingArea(links);
        }

        if (UpdateEscape(links) || _surroundings.MoverState != EBotMoverState.NearDoor)
        {
            return;
        }

        if (Time.time > _nextWantPassCheck && Phase != EBotDoorPhase.Entering)
        {
            _nextWantPassCheck = Time.time + opener.GetNextWantPassCheckPeriod();
            CheckCurrentDoor();
            _searchCloseDoorTime = Time.time + 0.05f;
            SearchCloseDoor(links, _owner.Position, out var wantPass);
            if (!wantPass && Phase != EBotDoorPhase.Entering)
            {
                if (IsCurrentDoorBusy)
                {
                    WaitBusyDoor();
                }
                else
                {
                    ExitToDefault(LastReason);
                }

                return;
            }
        }

        if (Phase != EBotDoorPhase.Entering)
        {
            if (IsCurrentDoorBusy)
            {
                WaitBusyDoor();
                return;
            }

            if (!HaveValidCurrentDoor)
            {
                ExitToDefault(EBotDoorDecisionReason.NoCandidate);
                return;
            }

            if (Phase == EBotDoorPhase.Wait)
            {
                SetPhase(EBotDoorPhase.Approach);
            }
        }

        if (!HaveValidCurrentDoor)
        {
            return;
        }

        _interactPosition = GetInteractPosition();
        var distance = _owner.SqrDistHorizontal(_interactPosition);
        if (distance < _bestSDistToInteractPosition)
        {
            _bestSDistToInteractPosition = distance;
            _bestSDistTime = Time.time;
        }

        if (Time.time - _bestSDistTime > STUCK_PERIOD && Phase != EBotDoorPhase.Entering)
        {
            LastReason = EBotDoorDecisionReason.StuckForced;
            InteractionWithDoor();
        }
        else if (distance > DIST_SQR_TO_INTERACT)
        {
            _nextWantPassCheck = Time.time + WANT_PASS_CHECK_PERIOD;
        }
        else if (_currentDoorLink.ShallInteract() && Phase != EBotDoorPhase.Entering)
        {
            InteractionWithDoor();
        }
    }

    public DoorInteractionStatus UpdateDoorInteractionStatus()
    {
        if (Phase == EBotDoorPhase.Escape || _surroundings.MoverState == EBotMoverState.NearDoor)
        {
            return DoorInteractionStatus.OpeningDoor;
        }

        CheckCurrentDoor();
        if (IsInteracting)
        {
            _owner.Steering.SetYAngle(0f);
            if (Phase == EBotDoorPhase.Interacting && Time.time > _traversingEnd)
            {
                EndInteraction();
            }

            return GetInteractionStatus();
        }

        var links = _surroundings.Links;
        if (links != _lastSearchLinks)
        {
            _lastSearchLinks = links;
            _searchCloseDoorTime = 0f;
        }

        if (FrameTime > _searchCloseDoorTime)
        {
            var position = _owner.Position;
            _searchCloseDoorTime = FrameTime + GetNextSearchPeriod(links, position);
            var found = SearchCloseDoor(links, position, out var wantPass);
            if (StopSprintBeforeDoor(links, position))
            {
                _runBlockedUntil = FrameTime + STOP_SPRINT_PERIOD;
            }

            if (found && wantPass)
            {
                TryPassCurrentDoor();
            }
        }

        return GetInteractionStatus();
    }

    public Il2CppSystem.Collections.Generic.List<NavMeshDoorLink> FindCurrentDoorLinks()
    {
        CheckCurrentDoor();
        return _owner.NearDoorData.CurrentDoorLinks();
    }

    public void Interact(Door door, EInteractionType interactionType)
    {
        if (door == null)
        {
            return;
        }

        var link = FindLinkForDoor(door);
        if (!CanInteractWithDoor(door, link, interactionType))
        {
            _owner.StopMove();
            _owner.Mover.SetMoverState(EBotMoverState.Default);
            return;
        }

        _lastInteractingDoor = door;
        opener._lastInteractingDoor = door;
        if (link != null)
        {
            if (link.Link.LastInteractByBotTime + INTERACT_COOLDOWN > Time.time)
            {
                LeaveNearDoor();
                LastReason = EBotDoorDecisionReason.InteractCooldown;
                return;
            }

            link.Link.LastInteractByBotTime = Time.time;
            SetCurrentDoorLink(link);
        }

        var isEntering = false;
        switch (interactionType)
        {
            case EInteractionType.Open:
            case EInteractionType.Breach:
                Action = interactionType == EInteractionType.Open ? EBotDoorAction.Open : EBotDoorAction.Breach;
                if (link != null)
                {
                    link.Link.LastOpenByBotTime = Time.time;
                    link.LastOpenByBotId = _owner.Id;
                }

                isEntering = RunEnteringDoorSequence();
                break;
            case EInteractionType.Close:
                Action = EBotDoorAction.Close;
                break;
        }

        SetPhase(isEntering ? EBotDoorPhase.Entering : EBotDoorPhase.Interacting);
        LastReason = EBotDoorDecisionReason.Interacted;
        _lastInteractTime = Time.time;
        _traversingEnd = Time.time + (interactionType == EInteractionType.Breach ? INTERACT_PERIOD_BREACH : opener.InteractPeriodStandart);
        _owner.GetPlayer.CurrentManagedState.StartDoorInteraction(door, new InteractionResult(interactionType), null);
    }

    public bool PathCrossesOpenDoor(Il2CppStructArray<Vector3> points)
    {
        var links = DoorLinks.Get(_owner.NearDoorData.CurrentDoorLinks());
        foreach (var link in links)
        {
            if (!link.HasDoor || link.DoorState != EDoorState.Open)
            {
                continue;
            }

            for (var i = 0; i < points.Length - 1; i++)
            {
                if (CrossesOpenLeaf(link, points[i], points[i + 1]))
                {
                    return true;
                }
            }
        }

        return false;
    }

    public bool LineCrossesOpenDoor(Vector3 from, Vector3 to)
    {
        var links = DoorLinks.Get(_owner.NearDoorData.CurrentDoorLinks());
        foreach (var link in links)
        {
            if (link.HasDoor && link.DoorState == EDoorState.Open && CrossesOpenLeaf(link, from, to))
            {
                return true;
            }
        }

        return false;
    }

    private static bool CrossesOpenLeaf(DoorLinkState link, Vector3 from, Vector3 to)
    {
        const float maxDeltaY = 1.6f;
        return (Math.Abs(from.y - link.Open1.y) <= maxDeltaY || Math.Abs(to.y - link.Open1.y) <= maxDeltaY)
            && DoorPathCheck.SegmentsCross(
                DoorPathCheck.ToXZ(from),
                DoorPathCheck.ToXZ(to),
                DoorPathCheck.ToXZ(link.Close1),
                DoorPathCheck.ToXZ(link.OpenLeafCheckEnd)
            );
    }

    private void CheckCurrentDoor()
    {
        if (HaveValidCurrentDoor)
        {
            if (_currentDoorLink.DoorState == EDoorState.Interacting && _currentDoorLink.Door.CurrentAngle <= 90f)
            {
                _owner.MovementPause(WAIT_DOOR_PAUSE);
            }
        }
        else if (!IsInteracting)
        {
            LeaveNearDoor();
        }
    }

    private void SetPhase(EBotDoorPhase phase)
    {
        Phase = phase;
        opener.NearDoor = phase is not (EBotDoorPhase.None or EBotDoorPhase.Escape);
        opener._Interacting_k__BackingField = IsInteracting;
    }

    private void SetCurrentDoorLink(DoorLinkState link)
    {
        if (link == _currentDoorLink)
        {
            return;
        }

        _currentDoorLink = link;
        opener._currentDoorLink = link?.Link;
    }

    private DoorInteractionStatus GetInteractionStatus()
    {
        return opener.NearDoor || _runBlockedUntil > FrameTime ? DoorInteractionStatus.OpeningDoor : DoorInteractionStatus.CanRun;
    }

    private void WaitBusyDoor()
    {
        _owner.Mover.SetMoverState(EBotMoverState.NearDoor);
        if (!IsInteracting)
        {
            SetPhase(EBotDoorPhase.Wait);
        }

        LastReason = EBotDoorDecisionReason.DoorBusy;
    }

    private void LeaveNearDoor()
    {
        if (Phase == EBotDoorPhase.Escape)
        {
            return;
        }

        if (_surroundings.MoverState != EBotMoverState.Default)
        {
            _owner.Mover.SetMoverState(EBotMoverState.Default);
        }

        if (Phase is EBotDoorPhase.Approach or EBotDoorPhase.Wait)
        {
            SetPhase(EBotDoorPhase.None);
        }
    }

    private void ExitToDefault(EBotDoorDecisionReason reason)
    {
        ResetCurrentDoor();
        LeaveNearDoor();
        LastReason = reason;
    }

    private void ResetCurrentDoor()
    {
        SetCurrentDoorLink(null);
        _interactCacheLink = null;
        _breachRoll = null;
        Action = EBotDoorAction.None;
    }

    private void EndInteraction()
    {
        opener.OnEndInteractField?.Invoke();
        ResetCurrentDoor();
        SetPhase(EBotDoorPhase.None);
        LastReason = EBotDoorDecisionReason.InteractionDone;
    }

    private void CheckStuckPhases()
    {
        if (Phase == EBotDoorPhase.Entering && Time.time > _enteringStart + ENTERING_MAX_SEC)
        {
            _enteringGeneration++;
            FinishEntering(EBotDoorDecisionReason.EnteringTimeout);
        }
        else if (Phase == EBotDoorPhase.Interacting && Time.time > _traversingEnd + INTERACTING_END_GRACE)
        {
            EndInteraction();
        }
    }

    private void UpdateIdlePhase()
    {
        if (
            Phase is not (EBotDoorPhase.None or EBotDoorPhase.Wait)
            || Phase == EBotDoorPhase.Wait && LastReason == EBotDoorDecisionReason.NoEscape && _inMovingDoorSwingArea
        )
        {
            return;
        }

        if (IsWaitingForBusyDoor)
        {
            SetPhase(EBotDoorPhase.Wait);
            LastReason = EBotDoorDecisionReason.DoorBusy;
        }
        else
        {
            SetPhase(EBotDoorPhase.None);
        }
    }

    private float GetNextSearchPeriod(DoorLinkState[] links, Vector3 position)
    {
        var nearest = float.MaxValue;
        foreach (var link in links)
        {
            link.IsCloser(position, ref nearest);
        }

        if (nearest == float.MaxValue)
        {
            return SEARCH_PERIOD_MAX;
        }

        var period = (MathF.Sqrt(nearest) - MAX_DIST) / SEARCH_MAX_BOT_SPEED;
        if (period >= SEARCH_PERIOD_NEAR)
        {
            return Math.Min(period, SEARCH_PERIOD_MAX);
        }

        return Math.Max(period, _owner.Mover.Sprinting ? SEARCH_PERIOD_NEAR_SPRINT : SEARCH_PERIOD_NEAR);
    }

    private bool StopSprintBeforeDoor(DoorLinkState[] links, Vector3 position)
    {
        foreach (var link in links)
        {
            if (
                Math.Abs(position.y + 1f - link.Open1.y) < SAME_FLOOR_DELTA_Y
                && link.GetLeastSqrDistance(position) <= STOP_SPRINT_DIST_SQR
                && link.HasDoor
                && link.GetSqrDistance(position) <= STOP_SPRINT_DIST_SQR
                && _path.Crosses(link, STOP_SPRINT_DIST)
            )
            {
                _owner.Mover.SprintPause(STOP_SPRINT_PERIOD);
                return true;
            }
        }

        return false;
    }

    private void TryPassCurrentDoor()
    {
        if (!HaveValidCurrentDoor)
        {
            return;
        }

        var state = _currentDoorLink.DoorState;
        _breachRoll ??= state == EDoorState.Shut && MyExtensions.IsTrue100(_owner.Settings.FileSettings.Move.BREACH_CHANCE_100);
        Action =
            state == EDoorState.Open ? EBotDoorAction.Close
            : _breachRoll == true ? EBotDoorAction.Breach
            : EBotDoorAction.Open;
        _interactPosition = GetInteractPosition();
        _bestSDistToInteractPosition = _owner.SqrDistHorizontal(_interactPosition);
        _bestSDistTime = Time.time;
        _owner.Mover.SetMoverState(EBotMoverState.NearDoor);
        SetPhase(EBotDoorPhase.Approach);
        _nextWantPassCheck = Time.time + WANT_PASS_CHECK_PERIOD;
        if (_bestSDistToInteractPosition > DIST_SQR_TO_INTERACT)
        {
            _owner.Mover.CurrentStateGoToPoint(_interactPosition, false, DIST_TO_INTERACT, false, false);
        }
    }

    private Vector3 GetInteractPosition()
    {
        var door = _currentDoorLink.Door;
        var position =
            _breachRoll == true
                ? door.GetBreakInParameters(_owner.Position).InteractionPosition
                : door.GetInteractionPosition(_owner.Position);
        if (
            _interactCacheLink == _currentDoorLink
            && _interactCacheAction == Action
            && (position - _interactCacheBase).sqrMagnitude < 0.01f
        )
        {
            return _interactCachePos;
        }

        _interactCacheLink = _currentDoorLink;
        _interactCacheAction = Action;
        _interactCacheBase = position;
        _interactCachePos = GetSafeInteractPosition(_currentDoorLink, position);
        return _interactCachePos;
    }

    private Vector3 GetSafeInteractPosition(DoorLinkState link, Vector3 position)
    {
        var onNavMesh = NavMesh.SamplePosition(position, out var hit, INTERACT_SAMPLE_DIST, NavMesh.AllAreas) ? hit.position : position;
        if (!link.SwingArea.IsInside(onNavMesh, BOT_RADIUS))
        {
            return position;
        }

        var targetState = Action == EBotDoorAction.Close ? EDoorState.Shut : EDoorState.Open;
        return
            link.GetSwingEscapePoint(onNavMesh, BOT_RADIUS, targetState, out var escapePoint) == EDoorEscapeResult.Escape
            && (escapePoint - onNavMesh).sqrMagnitude <= MAX_INTERACT_SHIFT * MAX_INTERACT_SHIFT
            ? escapePoint
            : position;
    }

    private bool SearchCloseDoor(DoorLinkState[] links, Vector3 position, out bool wantPass)
    {
        _path.Start(position);
        var found = SearchCloseDoorInner(links, position, out wantPass);
        UpdateIdlePhase();
        return found;
    }

    private bool SearchCloseDoorInner(DoorLinkState[] links, Vector3 position, out bool wantPass)
    {
        wantPass = false;
        var closest = GetClosestLink(links, position, null);
        if (closest != _currentDoorLink)
        {
            ResetCurrentDoor();
        }

        if (closest != null && DoorLinkState.GetSqrDistance(closest.DoorPosition, position) > FORGET_DIST_SQR)
        {
            closest = null;
        }

        SetCurrentDoorLink(closest);
        if (closest == null)
        {
            LastReason = EBotDoorDecisionReason.NoCandidate;
            return false;
        }

        var distance = closest.GetSqrDistance(position);
        if (distance < CHECK_RUN_DIST_SQR)
        {
            CheckCanRun(closest, position);
        }

        if (distance >= OPEN_DIST_SQR)
        {
            return false;
        }

        wantPass = WantPassTheDoor(closest, position);
        if (wantPass)
        {
            return true;
        }

        if (links.Length <= 1 || _surroundings.MoverState == EBotMoverState.NearDoor)
        {
            return false;
        }

        var other = GetClosestLink(links, position, closest);
        if (other == null)
        {
            return false;
        }

        SetCurrentDoorLink(other);
        wantPass = WantPassTheDoor(other, position);
        return true;
    }

    private DoorLinkState GetClosestLink(DoorLinkState[] links, Vector3 position, DoorLinkState exclude)
    {
        DoorLinkState closest = null;
        var minDistance = MAX_DIST_SQR;
        foreach (var link in links)
        {
            var distance = minDistance;
            if (link != exclude && link.IsCloser(position, ref distance) && !IsOwnFreshOpenedDoor(link))
            {
                minDistance = distance;
                closest = link;
            }
        }

        return closest;
    }

    private DoorLinkState FindLinkForDoor(Door door)
    {
        if (_currentDoorLink != null && _currentDoorLink.Door.Pointer == door.Pointer)
        {
            return _currentDoorLink;
        }

        foreach (var link in DoorLinks.Get(_owner.NearDoorData.CurrentDoorLinks()))
        {
            if (link.HasDoor && link.Door.Pointer == door.Pointer)
            {
                return link;
            }
        }

        return null;
    }

    private bool IsMyInteractingDoor(DoorLinkState link)
    {
        return IsInteracting && _lastInteractingDoor is not null && link.HasDoor && link.Door.Pointer == _lastInteractingDoor.Pointer;
    }

    private bool IsOwnFreshOpenedDoor(DoorLinkState link)
    {
        return _lastInteractingDoor is not null
            && link.Door.Pointer == _lastInteractingDoor.Pointer
            && link.DoorState == EDoorState.Open
            && (Phase == EBotDoorPhase.Entering || _lastInteractTime + OWN_DOOR_IGNORE_SEC > Time.time);
    }

    private void CheckCanRun(DoorLinkState link, Vector3 position)
    {
        Vector3 through;
        switch (link.DoorState)
        {
            case EDoorState.Shut:
                through = link.WayThroughShutDoor;
                break;
            case EDoorState.Open:
                through = link.WayThroughOpenLeaf;
                break;
            default:
                return;
        }

        var look = _owner.LookDirection;
        var length = MathF.Sqrt(look.x * look.x + look.y * look.y + look.z * look.z);
        if (Math.Abs(through.x * look.x + through.y * look.y + through.z * look.z) > RUN_ANGLE_COS * length)
        {
            _runBlockedUntil = Math.Max(_runBlockedUntil, _searchCloseDoorTime);
        }
        else if (DoorLinkState.GetSqrDistance(link.DoorPosition, position) < CHECK_RUN_DIST_SQR)
        {
            _owner.Mover.SprintPause(STOP_SPRINT_PERIOD);
            _runBlockedUntil = Time.time + STOP_SPRINT_PERIOD;
        }
    }

    private bool CanInteractWithDoor(Door door, DoorLinkState link, EInteractionType interactionType)
    {
        foreach (var filter in _interactFilters)
        {
            if (!filter.CanInteractWithDoor(_owner, door, link?.Link, interactionType))
            {
                return false;
            }
        }

        return true;
    }

    private void InteractionWithDoor()
    {
        if (!HaveValidCurrentDoor)
        {
            return;
        }

        var time = Time.time;
        _owner.Mover.SprintPause(STOP_SPRINT_PERIOD);
        _owner.MovementPause(opener.InteractPeriodStandart);
        if (time - _comeToDoorLast > PERIOD_DOOR_OPEN)
        {
            _comeToDoorLast = time;
            LastReason = EBotDoorDecisionReason.WaitSecondCall;
            return;
        }

        var door = _currentDoorLink.Door;
        if (!door.Operatable)
        {
            LastReason = EBotDoorDecisionReason.NotOperatable;
            return;
        }

        if (door.DoorState == EDoorState.Interacting)
        {
            LastReason = EBotDoorDecisionReason.DoorBusy;
            return;
        }

        if (ForcedNotClose(_currentDoorLink))
        {
            ExitToDefault(EBotDoorDecisionReason.ForcedStayOpen);
            return;
        }

        var position = _owner.Position;
        _path.Start(position);
        if (!WantPassTheDoor(_currentDoorLink, position))
        {
            ExitToDefault(LastReason);
            return;
        }

        switch (door.DoorState)
        {
            case EDoorState.Shut:
                if (_breachRoll == true)
                {
                    var breakIn = door.GetBreakInParameters(position);
                    _breachRoll = door.CanBeBreached && door.Operatable && door.IsOnBreachSide(breakIn.InteractionPosition);
                }

                Interact(door, _breachRoll == true ? EInteractionType.Breach : EInteractionType.Open);
                break;
            case EDoorState.Open:
                Interact(door, EInteractionType.Close);
                break;
        }
    }

    private bool ForcedNotClose(DoorLinkState link)
    {
        return link.LastOpenByBotId == _ownerId
            && link.Link.LastOpenByBotTime + PERIOD_FOR_DOOR_FORCED_STAY_OPENED_AFTER_OPEN_BY_BOT > Time.time
            && link.DoorState == EDoorState.Open;
    }

    private bool WantPassTheDoor(DoorLinkState link, Vector3 position)
    {
        if (!link.HasDoor)
        {
            return false;
        }

        if (ForcedNotClose(link))
        {
            LastReason = EBotDoorDecisionReason.ForcedStayOpen;
            return false;
        }

        var center = new Vector3(position.x, position.y + 1f, position.z);
        if (Math.Abs(center.y - link.Open1.y) >= SAME_FLOOR_DELTA_Y)
        {
            LastReason = EBotDoorDecisionReason.OtherFloor;
            return false;
        }

        Vector3 middle;
        switch (link.DoorState)
        {
            case EDoorState.Interacting:
                LastReason = EBotDoorDecisionReason.DoorBusy;
                if (Time.time > _nextWaitInteractedDoor)
                {
                    _nextWaitInteractedDoor = Time.time + 0.5f;
                    _owner.Mover.SprintPause(2f);
                }

                return false;
            case EDoorState.Locked:
                LastReason = EBotDoorDecisionReason.DoorLocked;
                return false;
            case EDoorState.Shut:
                middle = link.MidOpen;
                break;
            case EDoorState.Open:
                middle = link.MidClose;
                break;
            default:
                LastReason = EBotDoorDecisionReason.DoorBusy;
                return false;
        }

        if (DoorLinkState.GetSqrDistance(middle, center) > MAX_DIST_SQR)
        {
            LastReason = EBotDoorDecisionReason.TooFar;
            return false;
        }

        if (!_path.Crosses(link, PASS_CHECK_PATH_LENGTH))
        {
            LastReason = EBotDoorDecisionReason.PathNotCross;
            return false;
        }

        return true;
    }
}
