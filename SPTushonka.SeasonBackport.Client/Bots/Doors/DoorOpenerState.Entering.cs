using System;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Bots.Doors;

internal sealed partial class DoorOpenerState
{
    private const float ENTERING_MAX_SEC = 10f;
    private const float ENTERING_START_DELAY = 3f;
    private const float ENTERING_WALK_DELAY = 1.5f;
    private const float ENTERING_LOOK_DELAY = 1.2f;
    private const float ENTERING_SIDE_OFFSET = 0.75f;
    private const float ENTERING_LOOK_MIN_DIST = 3f;
    private const float ENTERING_LOOK_RAY = 10f;

    private int _enteringGeneration;
    private float _enteringStart;

    private bool RunEnteringDoorSequence()
    {
        if (_currentDoorLink == null || Phase == EBotDoorPhase.Entering || _owner.Memory.HaveEnemy)
        {
            return false;
        }

        _enteringGeneration++;
        _enteringStart = Time.time;

        var middle = _currentDoorLink.MidOpen;
        var opening = _currentDoorLink.Open2 - _currentDoorLink.Open1;
        var left = MyExtensions.Rotate90(opening, MyExtensions.ESideTurn.Left).normalized * ENTERING_SIDE_OFFSET;
        var right = MyExtensions.Rotate90(opening, MyExtensions.ESideTurn.Right).normalized * ENTERING_SIDE_OFFSET;
        var position = _owner.Position;
        var isLeftFar = (position - (middle + left)).sqrMagnitude > (position - (middle + right)).sqrMagnitude;
        var side = isLeftFar ? left : right;
        var afterDoor = middle + side;

        var lookForward = afterDoor + side * 100f;
        var lookLeft = afterDoor + side * 5f + 30f * MyExtensions.Rotate90(side, MyExtensions.ESideTurn.Left);
        var lookRight = afterDoor + side * 5f + 30f * MyExtensions.Rotate90(side, MyExtensions.ESideTurn.Right);
        afterDoor.y = middle.y - 1f;
        lookForward.y = middle.y;
        lookLeft.y = middle.y;
        lookRight.y = middle.y;

        _owner.Steering.LookToPoint(lookForward);
        var isRightFirst = MyExtensions.RandomBool();
        var firstLook = isRightFirst ? lookRight : lookLeft;
        var secondLook = isRightFirst ? lookLeft : lookRight;
        var generation = _enteringGeneration;
        RegisterEnteringStep(
            generation,
            ENTERING_START_DELAY,
            () =>
            {
                if (_owner.Memory.HaveEnemy)
                {
                    FinishEntering(EBotDoorDecisionReason.EnemyAbortedEntering);
                    return;
                }

                _owner.Steering.LookToPoint(lookForward);
                var reachDistance = _owner.Settings.FileSettings.Move.REACH_DIST;
                _owner.Mover.CurrentStateGoToPoint(afterDoor, false, reachDistance, false, false, false, true);
                RegisterEnteringStep(
                    generation,
                    ENTERING_WALK_DELAY,
                    () => LookAround(generation, afterDoor, firstLook, () => LookAround(generation, afterDoor, secondLook, EndEntering))
                );
            }
        );
        return true;
    }

    private void RegisterEnteringStep(int generation, float delay, Action step)
    {
        _owner.AITaskManager.RegisterDelayedTask(delay, (Action)Run);

        void Run()
        {
            if (generation != _enteringGeneration || Phase != EBotDoorPhase.Entering)
            {
                return;
            }

            try
            {
                step();
            }
            catch (Exception exception)
            {
                BotsFeature.Log.LogError($"Bot {_owner.Id} failed to enter a door: {exception}");
                FinishEntering(EBotDoorDecisionReason.EnteringError);
            }
        }
    }

    private void LookAround(int generation, Vector3 from, Vector3 lookPoint, Action next)
    {
        if (_owner.IsDead)
        {
            return;
        }

        if (_owner.Memory.HaveEnemy)
        {
            FinishEntering(EBotDoorDecisionReason.EnemyAbortedEntering);
            return;
        }

        if (_owner.Mover.IsComeTo(_owner.Settings.FileSettings.Move.REACH_DIST, false))
        {
            _owner.Mover.Stop();
        }

        Physics.Raycast(new Ray(from, lookPoint - from), out var hit, ENTERING_LOOK_RAY, LayersMaskController.HighPolyWithTerrainMask);
        var delay = 0f;
        if (hit.distance > ENTERING_LOOK_MIN_DIST)
        {
            delay = ENTERING_LOOK_DELAY;
            _owner.Steering.LookToPoint(lookPoint);
        }

        RegisterEnteringStep(generation, delay, next);
    }

    private void EndEntering()
    {
        if (_owner.IsDead)
        {
            return;
        }

        FinishEntering(EBotDoorDecisionReason.EnteringDone);
        _owner.Steering.LookToMovingDirection();
    }

    private void FinishEntering(EBotDoorDecisionReason reason)
    {
        if (Phase != EBotDoorPhase.Entering)
        {
            return;
        }

        SetPhase(EBotDoorPhase.Interacting);
        LastReason = reason;
        ResetCurrentDoor();
        _owner.Mover.SetMoverState(EBotMoverState.Default);
    }
}
