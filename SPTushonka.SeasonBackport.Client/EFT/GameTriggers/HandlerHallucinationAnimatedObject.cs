using System;
using Comfort.Common;
using Il2CppInterop.Runtime.Attributes;
using UnityEngine;
using PlayerHandler = Il2CppSystem.Action<EFT.IPlayer>;

namespace EFT.GameTriggers;

public class HandlerHallucinationAnimatedObject(IntPtr pointer) : MonoBehaviour(pointer)
{
    private const float MinLookDistanceSqr = 0.0001f;

    internal string _outerEnterTriggerId;
    internal string _innerEnterTriggerId;
    internal string _innerExitTriggerId;
    internal Transform _animatedObject;
    internal float _chance = 0.5f;
    internal float _duration = 3f;
    internal float _cooldown = 30f;
    internal bool _trackPlayer;
    internal AnimationCurve _positionX;
    internal AnimationCurve _positionY;
    internal AnimationCurve _positionZ;
    internal AnimationCurve _rotationX;
    internal AnimationCurve _rotationY;
    internal AnimationCurve _rotationZ;
    private IPlayer _player;
    private PlayerHandler _playerDeadOrUnspawnHandler;
    private Vector3 _basePosition;
    private Quaternion _baseRotation;
    private bool _isInsideInner;
    private bool _isShown;
    private float _startTime;
    private float _cooldownEndTime;

    public void Awake()
    {
        _basePosition = _animatedObject.localPosition;
        _baseRotation = _animatedObject.localRotation;
        SetVisible(false);
    }

    public void Start()
    {
        var triggers = TriggersEmitter.Instance;
        triggers.Subscribe(_outerEnterTriggerId, (Action<TriggerEvent>)OuterEnterHandler);
        triggers.Subscribe(_innerEnterTriggerId, (Action<TriggerEvent>)InnerEnterHandler);
        triggers.Subscribe(_innerExitTriggerId, (Action<TriggerEvent>)InnerExitHandler);
        enabled = false;
    }

    public void Update()
    {
        var progress = _duration <= 0f ? 1f : (Time.time - _startTime) / _duration;
        if (progress >= 1f)
        {
            Animate(1f);
            Hide();
            return;
        }

        Animate(progress);
    }

    public void OnDestroy()
    {
        UnsubscribePlayer();
    }

    [HideFromIl2Cpp]
    protected virtual void SetVisible(bool isVisible)
    {
        _animatedObject.gameObject.SetActive(isVisible);
    }

    private void Animate(float progress)
    {
        if (_trackPlayer)
        {
            LookAtPlayer();
        }
        else
        {
            ApplyCurves(progress);
        }
    }

    private void LookAtPlayer()
    {
        _animatedObject.SetLocalPositionAndRotation(_basePosition, _baseRotation);
        var world = Singleton<GameWorld>.Instance;
        var player = world == null ? null : world.MainPlayer;
        if (player == null || player.PlayerBones == null || player.PlayerBones.Head == null)
        {
            return;
        }

        var direction = player.PlayerBones.Head.position - _animatedObject.position;
        if (direction.sqrMagnitude >= MinLookDistanceSqr)
        {
            _animatedObject.rotation = Quaternion.LookRotation(direction, Vector3.up);
        }
    }

    private void ApplyCurves(float progress)
    {
        var position = new Vector3(_positionX.Evaluate(progress), _positionY.Evaluate(progress), _positionZ.Evaluate(progress));
        var rotation = Quaternion.Euler(_rotationX.Evaluate(progress), _rotationY.Evaluate(progress), _rotationZ.Evaluate(progress));
        _animatedObject.SetLocalPositionAndRotation(_basePosition + position, _baseRotation * rotation);
    }

    [HideFromIl2Cpp]
    private void OuterEnterHandler(TriggerEvent trigger)
    {
        if (TryGetYourPlayer(trigger, out var player))
        {
            SubscribePlayer(player);
            TryShow();
        }
    }

    [HideFromIl2Cpp]
    private void InnerEnterHandler(TriggerEvent trigger)
    {
        if (TryGetYourPlayer(trigger, out var player))
        {
            SubscribePlayer(player);
            _isInsideInner = true;
            Hide();
        }
    }

    [HideFromIl2Cpp]
    private void InnerExitHandler(TriggerEvent trigger)
    {
        if (TryGetYourPlayer(trigger, out _))
        {
            _isInsideInner = false;
        }
    }

    [HideFromIl2Cpp]
    private static bool TryGetYourPlayer(TriggerEvent trigger, out IPlayer player)
    {
        player = null;
        var world = Singleton<GameWorld>.Instance;
        if (world == null || world.MainPlayer == null || world.MainPlayer.RaidId != trigger.OriginPlayerRaidId)
        {
            return false;
        }

        player = world.MainPlayer.Cast<IPlayer>();
        return true;
    }

    private void TryShow()
    {
        if (!_isShown && !_isInsideInner && _cooldownEndTime <= Time.time && UnityEngine.Random.value < _chance)
        {
            Show();
        }
    }

    private void Show()
    {
        _startTime = Time.time;
        _isShown = true;
        Animate(0f);
        SetVisible(true);
        enabled = true;
    }

    private void Hide()
    {
        if (!_isShown)
        {
            return;
        }

        _isShown = false;
        _cooldownEndTime = Time.time + _cooldown;
        SetVisible(false);
        _animatedObject.SetLocalPositionAndRotation(_basePosition, _baseRotation);
        enabled = false;
    }

    [HideFromIl2Cpp]
    private void SubscribePlayer(IPlayer player)
    {
        if (_player != null && _player.Pointer == player.Pointer)
        {
            return;
        }

        UnsubscribePlayer();
        _player = player;
        _playerDeadOrUnspawnHandler = (Action<IPlayer>)PlayerDeadOrUnspawnHandler;
        _player.add_OnIPlayerDeadOrUnspawn(_playerDeadOrUnspawnHandler);
    }

    private void UnsubscribePlayer()
    {
        if (_player == null)
        {
            return;
        }

        _player.remove_OnIPlayerDeadOrUnspawn(_playerDeadOrUnspawnHandler);
        _player = null;
    }

    [HideFromIl2Cpp]
    private void PlayerDeadOrUnspawnHandler(IPlayer player)
    {
        UnsubscribePlayer();
        _isInsideInner = false;
        Hide();
    }
}
