using System;
using EFT;
using EFT.Interactive;
using UnityEngine;
using UnityEngine.AI;

namespace SPTushonka.SeasonBackport.Bots.Doors;

internal sealed partial class DoorOpenerState
{
    private const float ESCAPE_CHECK_PERIOD = 0.2f;
    private const float PUSH_TIME = 0.15f;
    private const float PUSH_MOVEMENT_PAUSE = 0.3f;
    private const float PUSH_SAMPLE_DIST = 0.3f;
    private const float PUSH_MAX_SNAP_SQR = 0.022500001f;
    private const float LEAF_OVERLAP_RADIUS = 0.3f;
    private const float SWING_CHECK_MAX_WAY = 2.5f;
    private const float SWING_CHECK_MAX_SPEED = 10f;

    private DoorLinkState _watchedLink;
    private DoorLinkState[] _swingLinks;
    private float _nextSwingCheck;
    private bool _inMovingDoorSwingArea;
    private float _nextEscapeCheck;
    private Vector3 _pushFrom;
    private Vector3 _pushTo;
    private float _pushStart;

    public bool InDoorSwingArea { get; private set; }

    public void UnwatchDoor()
    {
        if (_watchedLink == null)
        {
            return;
        }

        _watchedLink.StateChanged -= OnWatchedDoorStateChanged;
        _watchedLink = null;
    }

    private bool UpdateEscape(DoorLinkState[] links)
    {
        if (Phase == EBotDoorPhase.Escape)
        {
            UpdatePush();
            return true;
        }

        if (Phase == EBotDoorPhase.Wait && LastReason == EBotDoorDecisionReason.NoEscape && !_inMovingDoorSwingArea)
        {
            SetPhase(EBotDoorPhase.None);
        }

        if (IsInteracting || !InDoorSwingArea || _nextEscapeCheck > FrameTime)
        {
            return false;
        }

        _nextEscapeCheck = FrameTime + ESCAPE_CHECK_PERIOD;
        if (_inMovingDoorSwingArea)
        {
            var result = CheckEscapeFromMovingDoors(links, out var point);
            return ApplyEscapeResult(result, point, EBotDoorDecisionReason.Escape);
        }

        if (Phase == EBotDoorPhase.Approach)
        {
            return false;
        }

        var overlap = CheckLeafOverlap(links, out var overlapPoint);
        return ApplyEscapeResult(overlap, overlapPoint, EBotDoorDecisionReason.LeafOverlap);
    }

    private void UpdateDoorSwingArea(DoorLinkState[] links)
    {
        if (links == _swingLinks && FrameTime < _nextSwingCheck)
        {
            return;
        }

        var position = _owner.Position;
        var nearestDistance = float.MaxValue;
        DoorLinkState nearest = null;
        var isMoving = false;
        var shortestWay = SWING_CHECK_MAX_WAY;
        foreach (var link in links)
        {
            var way = link.GetWayToSwingArea(position, BOT_RADIUS);
            shortestWay = Math.Min(shortestWay, way);
            if (way > 0f || !link.SwingArea.IsInside(position, BOT_RADIUS))
            {
                continue;
            }

            var distance = DoorLinkState.GetSqrDistance(link.Close1, position);
            if (distance < nearestDistance)
            {
                nearestDistance = distance;
                nearest = link;
            }

            isMoving |= link.IsDoorMoving && !IsMyInteractingDoor(link);
        }

        // No bot covers the way to the next leaf before this time
        _swingLinks = links;
        _nextSwingCheck = FrameTime + shortestWay / SWING_CHECK_MAX_SPEED;
        InDoorSwingArea = nearest != null;
        WatchDoor(nearest);
        if (isMoving && !_inMovingDoorSwingArea)
        {
            _searchCloseDoorTime = 0f;
        }

        _inMovingDoorSwingArea = isMoving;
    }

    private void WatchDoor(DoorLinkState link)
    {
        if (link == _watchedLink)
        {
            return;
        }

        UnwatchDoor();
        if (link != null)
        {
            _watchedLink = link;
            link.StateChanged += OnWatchedDoorStateChanged;
        }
    }

    private void OnWatchedDoorStateChanged(DoorLinkState link, EDoorState next)
    {
        if (_owner == null || _owner.IsDead || _owner.BotState != EBotState.Active)
        {
            UnwatchDoor();
            return;
        }

        if (!DoorLinkState.IsMoving(next) || IsInteracting || Phase == EBotDoorPhase.Escape)
        {
            return;
        }

        var result = link.GetSwingEscapePoint(_owner.Position, BOT_RADIUS, out var point);
        ApplyEscapeResult(result, point, EBotDoorDecisionReason.Escape);
    }

    private EDoorEscapeResult CheckEscapeFromMovingDoors(DoorLinkState[] links, out Vector3 escapePoint)
    {
        var position = _owner.Position;
        var result = EDoorEscapeResult.NotNeeded;
        foreach (var link in links)
        {
            if (!link.IsDoorMoving || IsMyInteractingDoor(link) || !link.SwingArea.IsInside(position, BOT_RADIUS))
            {
                continue;
            }

            switch (link.GetSwingEscapePoint(position, BOT_RADIUS, out escapePoint))
            {
                case EDoorEscapeResult.Escape:
                    return EDoorEscapeResult.Escape;
                case EDoorEscapeResult.NoEscape:
                    result = EDoorEscapeResult.NoEscape;
                    break;
            }
        }

        escapePoint = position;
        return result;
    }

    private EDoorEscapeResult CheckLeafOverlap(DoorLinkState[] links, out Vector3 escapePoint)
    {
        var position = _owner.Position;
        var result = EDoorEscapeResult.NotNeeded;
        foreach (var link in links)
        {
            if (!link.HasDoor || link.IsDoorMoving || !link.SwingArea.IsInside(position, BOT_RADIUS))
            {
                continue;
            }

            switch (link.GetLeafOverlapEscape(position, LEAF_OVERLAP_RADIUS, out escapePoint))
            {
                case EDoorEscapeResult.Escape:
                    return EDoorEscapeResult.Escape;
                case EDoorEscapeResult.NoEscape:
                    result = EDoorEscapeResult.NoEscape;
                    break;
            }
        }

        escapePoint = position;
        return result;
    }

    private bool ApplyEscapeResult(EDoorEscapeResult result, Vector3 point, EBotDoorDecisionReason reason)
    {
        switch (result)
        {
            case EDoorEscapeResult.Escape:
                StartPush(point, reason);
                return true;
            case EDoorEscapeResult.NoEscape:
                if (Phase == EBotDoorPhase.None && reason == EBotDoorDecisionReason.Escape)
                {
                    SetPhase(EBotDoorPhase.Wait);
                }

                LastReason = EBotDoorDecisionReason.NoEscape;
                return false;
            default:
                return false;
        }
    }

    private void StartPush(Vector3 point, EBotDoorDecisionReason reason)
    {
        if (Phase is EBotDoorPhase.Approach or EBotDoorPhase.Wait)
        {
            ExitToDefault(reason);
        }

        LastReason = reason;
        SetPhase(EBotDoorPhase.Escape);
        _pushFrom = _owner.Position;
        _pushTo = point;
        _pushStart = Time.time;
        _owner.MovementPause(PUSH_TIME + PUSH_MOVEMENT_PAUSE);
    }

    private void UpdatePush()
    {
        var progress = Math.Clamp((Time.time - _pushStart) / PUSH_TIME, 0f, 1f);
        if (TryPushStep(Vector3.Lerp(_pushFrom, _pushTo, progress)) && progress < 1f)
        {
            return;
        }

        LastReason = EBotDoorDecisionReason.EscapeDone;
        SetPhase(EBotDoorPhase.None);
        _searchCloseDoorTime = 0f;
        _nextEscapeCheck = Time.time + ESCAPE_CHECK_PERIOD;
    }

    private bool TryPushStep(Vector3 position)
    {
        if (!NavMesh.SamplePosition(position, out var hit, PUSH_SAMPLE_DIST, NavMesh.AllAreas))
        {
            return false;
        }

        var point = hit.position;
        var deltaX = point.x - position.x;
        var deltaZ = point.z - position.z;
        if (deltaX * deltaX + deltaZ * deltaZ > PUSH_MAX_SNAP_SQR)
        {
            return false;
        }

        var mover = _owner.Mover;
        var previous = mover._positionOnWay;
        mover._positionOnWay = point;
        if ((int)mover.SetPosition(point) is not (0 or 3))
        {
            mover._positionOnWay = previous;
            return false;
        }

        var time = Time.time;
        mover._prevSuccessLinkedFrom = point;
        mover._prevPosLinkedTime = time;
        mover._lastGoodCastPoint = point;
        mover._lastGoodCastPointTime = time;
        mover._lastCorrectPositionOnWay = point;
        mover._lastCorrectPositionOnWayTime = time;
        return true;
    }
}
