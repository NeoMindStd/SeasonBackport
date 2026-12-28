using System;
using System.Numerics;
using EFT;
using EFT.Interactive;
using Vector3 = UnityEngine.Vector3;

namespace SPTushonka.SeasonBackport.Bots.Doors;

internal sealed class DoorPathCheck(BotOwner owner)
{
    private const int PASS_CHECK_MAX_CORNERS = 8;
    private const float PASS_CHECK_BACK_OFFSET = 0.25f;
    private const float PASS_CHECK_END_OFFSET = 0.5f;
    private const float MAX_LENGTH = 5.2f;

    private readonly Vector2[] _points = new Vector2[PASS_CHECK_MAX_CORNERS + 1];
    private readonly float[] _lengths = new float[PASS_CHECK_MAX_CORNERS + 1];
    private Vector3 _position;
    private bool _isBuilt;
    private int _count;

    public void Start(Vector3 position)
    {
        _position = position;
        _isBuilt = false;
    }

    private void Build()
    {
        _isBuilt = true;
        _count = 0;
        var path = owner.Mover._moverStateMachine.DefaultMoverState.PathController.CurPath;
        if (path == null)
        {
            return;
        }

        var corners = path.Corners;
        var first = path.CurIndex;
        var last = first + Math.Min(corners.Length - first, PASS_CHECK_MAX_CORNERS) - 1;
        var previous = ToXZ(_position);
        var length = 0f;
        for (var i = first; i <= last; i++)
        {
            var corner = ToXZ(corners[i]);
            var step = corner - previous;
            var distance = step.Length();
            if (distance < 0.001f)
            {
                continue;
            }

            var dir = step / distance;
            if (_count == 0)
            {
                Add(previous - dir * PASS_CHECK_BACK_OFFSET, -PASS_CHECK_BACK_OFFSET);
            }

            if (length + distance >= MAX_LENGTH)
            {
                Add(previous + dir * (MAX_LENGTH - length), MAX_LENGTH);
                return;
            }

            length += distance;
            Add(i == last ? corner + dir * PASS_CHECK_END_OFFSET : corner, length);
            previous = corner;
        }
    }

    public bool Crosses(DoorLinkState link, float maxLength)
    {
        if (!_isBuilt)
        {
            Build();
        }

        var isOpen = link.DoorState == EDoorState.Open;
        var start = ToXZ(isOpen ? link.Close1 : link.Open1);
        var end = ToXZ(isOpen ? link.OpenLeafCheckEnd : link.Open2);
        for (var i = 0; i < _count - 1; i++)
        {
            var length = _lengths[i];
            if (length >= maxLength)
            {
                return false;
            }

            var point = _points[i + 1];
            if (_lengths[i + 1] > maxLength)
            {
                point = Vector2.Lerp(_points[i], point, (maxLength - length) / (_lengths[i + 1] - length));
            }

            if (SegmentsCross(_points[i], point, start, end))
            {
                return true;
            }
        }

        return false;
    }

    public static bool SegmentsCross(Vector2 a, Vector2 b, Vector2 c, Vector2 d)
    {
        var sideC = Cross(b - a, c - a);
        var sideD = Cross(b - a, d - a);
        if (sideC * sideD > 0f || sideC == 0f && sideD == 0f)
        {
            return false;
        }

        return Cross(d - c, a - c) * Cross(d - c, b - c) <= 0f;
    }

    public static Vector2 ToXZ(Vector3 position)
    {
        return new Vector2(position.x, position.z);
    }

    private void Add(Vector2 point, float length)
    {
        _points[_count] = point;
        _lengths[_count] = length;
        _count++;
    }

    private static float Cross(Vector2 a, Vector2 b)
    {
        return a.X * b.Y - a.Y * b.X;
    }
}
