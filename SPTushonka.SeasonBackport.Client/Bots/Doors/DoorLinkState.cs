using System;
using EFT.Interactive;
using UnityEngine;
using UnityEngine.AI;

namespace SPTushonka.SeasonBackport.Bots.Doors;

internal sealed class DoorLinkState(NavMeshDoorLink link, Door door)
{
    private const float OPEN_LEAF_CHECK_EXTEND = 0.15f;
    private const float SAME_FLOOR_DELTA_Y = 0.6f;

    private readonly float _swingRadius = MathF.Sqrt(
        Math.Max(
            GetSqrDistance(link.Close1, link.Open2),
            Math.Max(GetSqrDistance(link.Close1, link.Close2_Normal), GetSqrDistance(link.Close1, link.Close2_Breach))
        )
    );
    private readonly bool _carves = link.ShallTryInteract;
    private readonly NavMeshObstacle _openedCarver = link.Carver_Opened;
    private readonly NavMeshObstacle _breachedCarver = link.Carver_Breached;
    private EDoorState _movingToState = door != null ? door.DoorState : EDoorState.None;

    public event Action<DoorLinkState, EDoorState> StateChanged;

    public NavMeshDoorLink Link { get; } = link;
    public Door Door { get; } = door;
    public Vector3 DoorPosition { get; } = door != null ? door.transform.position : default;
    public int Id { get; } = link.Id;
    public Vector3 Close1 { get; } = link.Close1;
    public Vector3 Open1 { get; } = link.Open1;
    public Vector3 Open2 { get; } = link.Open2;
    public Vector3 MidOpen { get; } = link.MidOpen;
    public Vector3 MidClose { get; } = link.MidClose;
    public Vector3 OpenLeafCheckEnd { get; } = ExtendLeaf(link.Close1, link.Close2_Normal);
    public Vector3 WayThroughShutDoor { get; } = GetWayThrough(link.Open1 - link.Open2);
    public Vector3 WayThroughOpenLeaf { get; } = GetWayThrough(link.Close1 - ExtendLeaf(link.Close1, link.Close2_Normal));
    public DoorSwingArea SwingArea { get; } = new(link.Close1, link.Open2, link.Close2_Normal, link.Close2_Breach);
    public int LastOpenByBotId { get; set; }

    // Unity's null check and the DoorState getter are slow calls into the game
    public bool HasDoor
    {
        get { return Door is not null && Door.m_CachedPtr != IntPtr.Zero; }
    }

    public EDoorState DoorState
    {
        get { return Door._doorState; }
    }

    public bool IsDoorMoving
    {
        get { return HasDoor && IsMoving(DoorState); }
    }

    public static bool IsMoving(EDoorState state)
    {
        return state is EDoorState.Interacting or EDoorState.Breaching;
    }

    public static float GetSqrDistance(Vector3 a, Vector3 b)
    {
        var x = a.x - b.x;
        var y = a.y - b.y;
        var z = a.z - b.z;
        return x * x + y * y + z * z;
    }

    public float GetSqrDistance(Vector3 position)
    {
        return GetSqrDistance(DoorState == EDoorState.Open ? MidClose : MidOpen, position);
    }

    public float GetLeastSqrDistance(Vector3 position)
    {
        return Math.Min(GetSqrDistance(MidClose, position), GetSqrDistance(MidOpen, position));
    }

    public float GetWayToSwingArea(Vector3 position, float radius)
    {
        var x = position.x - Close1.x;
        var z = position.z - Close1.z;
        return Math.Max(MathF.Sqrt(x * x + z * z) - _swingRadius - radius, Math.Abs(position.y + 1f - Close1.y) - SAME_FLOOR_DELTA_Y);
    }

    public bool IsCloser(Vector3 position, ref float sqrDistance)
    {
        if (GetLeastSqrDistance(position) >= sqrDistance || !HasDoor)
        {
            return false;
        }

        var distance = GetSqrDistance(position);
        if (distance >= sqrDistance)
        {
            return false;
        }

        sqrDistance = distance;
        return true;
    }

    public bool ShallInteract()
    {
        return !_carves || !IsCarving(_openedCarver) && !IsCarving(_breachedCarver);
    }

    // The game enables the carvers of an open leaf only here. SetAllCarvers leaves them disabled
    public void InitCarveState()
    {
        if (!_carves || !HasDoor)
        {
            return;
        }

        var isOpen = DoorState == EDoorState.Open;
        InitCarver(_openedCarver, isOpen);
        InitCarver(_breachedCarver, isOpen);
    }

    public void OnDoorStateChanged(EDoorState previous, EDoorState next)
    {
        _movingToState = next switch
        {
            EDoorState.Interacting => previous == EDoorState.Open ? EDoorState.Shut : EDoorState.Open,
            EDoorState.Breaching => EDoorState.Open,
            _ => next,
        };
        StateChanged?.Invoke(this, next);
    }

    public EDoorEscapeResult GetSwingEscapePoint(Vector3 position, float radius, out Vector3 escapePoint)
    {
        if (IsDoorMoving && _movingToState is EDoorState.Open or EDoorState.Shut)
        {
            return GetSwingEscapePoint(position, radius, _movingToState, out escapePoint);
        }

        escapePoint = position;
        return EDoorEscapeResult.NotNeeded;
    }

    public EDoorEscapeResult GetSwingEscapePoint(Vector3 position, float radius, EDoorState state, out Vector3 escapePoint)
    {
        if (!HasDoor)
        {
            escapePoint = position;
            return EDoorEscapeResult.NotNeeded;
        }

        return SwingArea.GetEscapePoint(
            position,
            radius,
            GetLeafEnd(Door.CurrentAngle),
            GetLeafEnd(GetTargetAngle(state)),
            out escapePoint
        );
    }

    public EDoorEscapeResult GetLeafOverlapEscape(Vector3 position, float radius, out Vector3 escapePoint)
    {
        if (!HasDoor || IsDoorMoving)
        {
            escapePoint = position;
            return EDoorEscapeResult.NotNeeded;
        }

        return SwingArea.GetLeafOverlapEscape(position, radius, GetLeafEnd(Door.CurrentAngle), out escapePoint);
    }

    private float GetTargetAngle(EDoorState state)
    {
        var angle = Door.GetAngle(state);
        if (state != EDoorState.Open || DoorState != EDoorState.Breaching)
        {
            return angle;
        }

        var keys = Door.KickCurve.keys;
        return keys.Length == 0 ? angle : angle * keys[keys.Length - 1].value;
    }

    private Vector3 GetLeafEnd(float angle)
    {
        var transform = Door.transform;
        return transform.position + Door.GetDoorRotation(angle) * WorldInteractiveObject.GetRotationAxis(Door.DoorForward, transform);
    }

    private static Vector3 ExtendLeaf(Vector3 hinge, Vector3 end)
    {
        var leaf = end - hinge;
        var length = leaf.magnitude;
        return length > 0.0001f ? end + leaf / length * OPEN_LEAF_CHECK_EXTEND : end;
    }

    private static Vector3 GetWayThrough(Vector3 leaf)
    {
        return new Vector3(-leaf.z, leaf.y, leaf.x).normalized;
    }

    private static bool IsCarving(NavMeshObstacle carver)
    {
        return carver != null && carver.enabled && carver.carving;
    }

    private static void InitCarver(NavMeshObstacle carver, bool isOpen)
    {
        if (carver == null)
        {
            return;
        }

        carver.enabled = true;
        if (isOpen)
        {
            carver.carving = true;
        }
    }
}
