using System;
using System.Collections.Generic;
using EFT;
using Il2CppInterop.Runtime.Injection;
using UnityEngine;

public class PovadyrHoldPositionLayer : PatrolStayAtPositionLayer
{
    private const int LayerPriority = 2;
    private const float Radius = 30f;
    private const float MaxOffset = Radius * 0.7f;
    private const float START_SPACING = 20f;
    private const float FIRST_SPACING_COEF = 0.75f;
    private const float MIN_SPACING = 2f;
    private const float SPACING_STEP = 5f;

    private Vector3 _searchCenter;
    private bool _centerSet;
    private bool _spacedSearchPending;
    private float _spacing;
    private int _lastSpacedTryFrame;

    public PovadyrHoldPositionLayer(IntPtr pointer)
        : base(pointer) { }

    public PovadyrHoldPositionLayer(BotOwner bot)
        : base(ClassInjector.DerivedConstructorPointer<PovadyrHoldPositionLayer>())
    {
        ClassInjector.DerivedConstructorBody(this);
        ClassInjector.InvokeBaseConstructor<PatrolStayAtPositionLayer>(this, bot, LayerPriority, false, CoverLevel.Lay, false);
    }

    public override string Name()
    {
        return "PovadyrHoldPos";
    }

    public override void OnActivate()
    {
        var center = ResolveCenter();
        _centerSet = true;
        _searchCenter = center + new Vector3(MyExtensions.Random(0f, MaxOffset), 0f, MyExtensions.Random(0f, MaxOffset));
        SetCorePosition(center);
        _cachedPoint = null;
        StartSpacedSearch();
    }

    public override void ManualUpdate()
    {
        TrySpacedPick();
        base.ManualUpdate();
    }

    public override bool IsPointGood(CustomNavigationPoint cachedPoint)
    {
        return cachedPoint != null && IsGood(cachedPoint.GroupPoint);
    }

    public override CustomNavigationPoint GetPoint()
    {
        if (!_centerSet)
        {
            return base.GetPoint();
        }

        if (!_spacedSearchPending)
        {
            if (IsPointGood(_cachedPoint))
            {
                return _cachedPoint;
            }

            StartSpacedSearch();
        }

        TrySpacedPick();
        return _spacedSearchPending ? _owner.Memory.BotCurrentCoverInfo.CovPoint : _cachedPoint;
    }

    private Vector3 ResolveCenter()
    {
        var zone = _owner.BotsGroup.BotZone?.TryCast<BotZone>();
        if (zone == null)
        {
            zone = _owner.SpawnBotZone;
        }

        return zone != null && zone.SpawnPoints.Count > 0 && zone.CenterOfSpawnPoints.sqrMagnitude > 0.01f
            ? zone.CenterOfSpawnPoints
            : _owner.Position;
    }

    private void StartSpacedSearch()
    {
        _spacedSearchPending = true;
        _spacing = START_SPACING;
        _lastSpacedTryFrame = -1;
    }

    private void TrySpacedPick()
    {
        if (!_spacedSearchPending || !_centerSet || Time.frameCount == _lastSpacedTryFrame)
        {
            return;
        }

        _lastSpacedTryFrame = Time.frameCount;
        var cover = FindSpacedPoint();
        if (cover != null)
        {
            _spacedSearchPending = false;
            _cachedPoint = cover;
            _owner.Memory.SetCoverPoints(cover);
            return;
        }

        if (_spacing <= MIN_SPACING)
        {
            _spacedSearchPending = false;
            _cachedPoint = null;
            _cachedPoint = FindFallbackPoint();
            return;
        }

        _spacing = Mathf.Max(MIN_SPACING, _spacing < START_SPACING ? _spacing - SPACING_STEP : _spacing * FIRST_SPACING_COEF);
    }

    private CustomNavigationPoint FindSpacedPoint()
    {
        var friends = CollectFriendAnchors();
        var core = _owner.StartCorePoint;
        List<CustomNavigationPoint> covers = [];
        foreach (var cover in _owner.Covers.GetClosePoints(_corePosition, Radius))
        {
            var point = cover.GroupPoint;
            if (
                IsGood(point)
                && (core == null || point.ConnectionGroup == core.ConnectionGroupId)
                && !IsTooCloseToFriends(point.Position, friends)
            )
            {
                covers.Add(cover);
            }
        }

        return covers.Count == 0 ? null : covers[UnityEngine.Random.Range(0, covers.Count)];
    }

    private CustomNavigationPoint FindFallbackPoint()
    {
        var cover = _owner.Covers.GetClosestPoint(_searchCenter, (Func<GroupPoint, bool>)IsGood);
        if (cover == null)
        {
            return base.GetPoint();
        }

        _owner.Memory.SetCoverPoints(cover);
        return cover;
    }

    private bool IsGood(GroupPoint point)
    {
        return !point.IsSpotted && point.IsFreeById(_owner.Id) && (point.Position - _corePosition).sqrMagnitude <= Radius * Radius;
    }

    private bool IsTooCloseToFriends(Vector3 position, List<Vector3> others)
    {
        foreach (var other in others)
        {
            if ((other - position).sqrMagnitude < _spacing * _spacing)
            {
                return true;
            }
        }

        return false;
    }

    private List<Vector3> CollectFriendAnchors()
    {
        List<Vector3> positions = [];
        foreach (var member in _owner.BotsGroup._members)
        {
            if (member == null || member == _owner || member.IsDead)
            {
                continue;
            }

            var cover = member.Memory.BotCurrentCoverInfo.CovPoint;
            positions.Add(cover == null ? member.Position : cover.GroupPoint.Position);
        }

        return positions;
    }
}
