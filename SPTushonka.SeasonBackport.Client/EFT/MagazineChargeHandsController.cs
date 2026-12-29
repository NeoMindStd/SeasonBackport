using System;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime.Attributes;
using SPTushonka.SeasonBackport.MagazineCharge;
using UnityEngine;

namespace EFT;

internal sealed class MagazineChargeHandsController(IntPtr pointer) : MagazineHandsController(pointer), IMagazineChargeHandsController
{
    private const float MaxPhaseTime = 3f;

    private ChargeSession _session;
    private MagazineChargeState _state;
    private MagazineChargeState _publishedState;
    private Magazine _magazine;
    private Callback<IQuickUseItem> _onUsedCallback;
    private Il2CppSystem.Action _onSpawned;
    private Il2CppSystem.Action _onHidden;
    private TaskCompletionSource<bool> _readySource;
    private EPhase _phase;
    private float _phaseTime;

    private enum EPhase
    {
        Created,
        Spawning,
        Charging,
        Removing,
        Hidden,
    }

    [HideFromIl2Cpp]
    public static void Take(Player player, ChargeSession session)
    {
        player.HandsController?.TryCast<Player.MedsController>()?.SetOnUsedCallback(new Action<Result<IQuickUseItem>>(_ => { }));
        player.HandsChangingEventField?.Invoke();

        void OnCompleted(Result<IQuickUseItem> result)
        {
            if (result.Failed)
            {
                MagazineCharger.Finish(session);
            }
        }

        var process = new Player.Process<Player.QuickUseItemController, IQuickUseItem>(
            player,
            new Func<Player.QuickUseItemController>(() => CreateController(player, session)),
            null,
            true
        );
        process.Proceed(null, new Action<Result<IQuickUseItem>>(OnCompleted), true);
    }

    public override void Spawn(float animationSpeed, Il2CppSystem.Action callback)
    {
        _onSpawned = callback;
        EnterPhase(EPhase.Spawning);
        Hands.Reset();
        _state = _state with { Active = true };
        Publish();
        Hands.Show(animationSpeed);
    }

    public override void Drop(float animationSpeed, Il2CppSystem.Action callback, bool fastDrop, Item nextControllerItem = null)
    {
        Destroyed = true;
        Cancel();

        if (_phase == EPhase.Hidden)
        {
            callback?.Invoke();
            return;
        }

        _onHidden += callback;
        FirearmsAnimator.SetAnimationSpeed(animationSpeed);
        if (_phase == EPhase.Spawning)
        {
            FinishSpawn();
            FinishRemove();
        }
        else if (_phase == EPhase.Charging)
        {
            BeginRemove();
        }
    }

    public override void Destroy()
    {
        EnterPhase(EPhase.Hidden);
        Cancel();
        if (_session != null)
        {
            BreakLoop();
            MagazineCharger.Finish(_session);
        }

        base.Destroy();

        _session = null;
        _onUsedCallback = null;
        _onSpawned = null;
        _onHidden = null;
    }

    public override void ManualUpdate(float deltaTime)
    {
        _phaseTime += deltaTime;
        FollowRoundTime();
        switch (_phase)
        {
            case EPhase.Spawning when _phaseTime > MaxPhaseTime:
                FinishSpawn();
                break;
            case EPhase.Removing when _phaseTime > MaxPhaseTime:
                FinishRemove();
                break;
            case EPhase.Charging when _state.Active && _session.IsOnLastRound && _magazine.Pointer == _session.Magazine.Pointer:
                PrepareNextMagazine();
                break;
        }
    }

    public override void FastForwardCurrentState()
    {
        if (_phase == EPhase.Spawning)
        {
            FinishSpawn();
        }
        else if (_phase == EPhase.Removing)
        {
            FinishRemove();
        }
    }

    public override void OnPlayerDead()
    {
        _onUsedCallback = null;
        Cancel();
    }

    public override void SetOnUsedCallback(Callback<IQuickUseItem> callback)
    {
        _onUsedCallback = callback;
    }

    public override Callback<IQuickUseItem> GetOnUsedCallback()
    {
        return _onUsedCallback;
    }

    public override void IEventsConsumerOnWeapIn()
    {
        if (_phase == EPhase.Spawning)
        {
            FinishSpawn();
        }
        else
        {
            _readySource?.TrySetResult(true);
        }
    }

    public override void IEventsConsumerOnWeapOut()
    {
        if (_phase == EPhase.Removing)
        {
            FinishRemove();
        }
    }

    public override void IEventsConsumerOnMagShow()
    {
        Hands?.ShowMagazine();
    }

    public override void IEventsConsumerOnMagHide()
    {
        Hands?.HideMagazine();
    }

    [HideFromIl2Cpp]
    public void Remove()
    {
        Cancel();
    }

    [HideFromIl2Cpp]
    public void CheckAmmo()
    {
        if (_phase != EPhase.Charging)
        {
            return;
        }

        var cartridge = _magazine.Cartridges.Last;
        _player.OnShowAmmoDetailsField?.Invoke(
            _magazine.Count,
            _magazine.MaxCount,
            Math.Max(_player.Profile.MagDrillsMastering, _magazine.CheckOverride),
            cartridge?.Name.Localized(),
            false
        );
        _player.InventoryController.StrictCheckMagazine(_magazine, true);
    }

    private static MagazineChargeHandsController CreateController(Player player, ChargeSession session)
    {
        var magazine = session.Magazines[0];
        var controller = Create<MagazineChargeHandsController>(player);
        controller._session = session;
        controller._magazine = magazine;
        controller._state = new MagazineChargeState(magazine.Id, session.IsUnload, false, false, session.GetRoundTime(magazine));
        controller.Hands.ShowPatron(session.IsUnload ? magazine.Cartridges.Last : session.Ammo);
        return controller;
    }

    [HideFromIl2Cpp]
    private void SwitchMagazine(Magazine magazine)
    {
        _magazine = magazine;
        _session.MagazineInHands = magazine;
        _state = _state with { MagazineId = magazine.Id };
        _readySource = new TaskCompletionSource<bool>();
        Publish();
    }

    [HideFromIl2Cpp]
    private void SetRoundTime(float roundTime)
    {
        if (!Mathf.Approximately(roundTime, _state.RoundTime))
        {
            _state = _state with { RoundTime = roundTime };
            Publish();
        }
    }

    private void StopLoop()
    {
        _state = _state with { Active = false };
        Publish();
    }

    private void BreakLoop()
    {
        _state = _state with { Active = false, Break = true };
        Publish();
    }

    private void FollowRoundTime()
    {
        if (_phase == EPhase.Charging && _state.Active && _session.Magazine?.Pointer == _magazine.Pointer)
        {
            SetRoundTime(_session.GetCurrentRoundTime(_state.RoundTime));
        }
    }

    private void PrepareNextMagazine()
    {
        if (_session.NextMagazine == null)
        {
            StopLoop();
        }
        else
        {
            SwitchMagazine(_session.NextMagazine);
        }
    }

    [HideFromIl2Cpp]
    private async Task WaitReady(Magazine magazine)
    {
        if (_magazine.Pointer != magazine.Pointer)
        {
            SwitchMagazine(magazine);
        }

        if (_readySource != null)
        {
            await Task.WhenAny(_readySource.Task, Task.Delay(TimeSpan.FromSeconds(MaxPhaseTime)));
            _readySource = null;
        }

        if (_phase == EPhase.Charging)
        {
            SetRoundTime(_session.GetRoundTime(magazine));
        }
    }

    [HideFromIl2Cpp]
    private async Task RunSession()
    {
        var session = _session;
        var isDone = false;
        try
        {
            using ChargeInterruption interruption = new(_player, Cancel);
            isDone = await session.Run(WaitReady);
        }
        catch (Exception ex)
        {
            MagazineChargeFeature.Log.LogError(ex);
        }

        if (_phase != EPhase.Charging)
        {
            return;
        }

        if (!isDone || _state.Active)
        {
            BreakLoop();
            await Task.Yield();
        }

        MagazineCharger.Finish(session);
        if (_phase == EPhase.Charging && !Destroyed)
        {
            var onUsed = _onUsedCallback;
            _onUsedCallback = null;
            onUsed?.Invoke(this);
        }
    }

    private void Cancel()
    {
        _session?.Cancel();
        _readySource?.TrySetResult(true);
    }

    private void FinishSpawn()
    {
        SetupProp();
        EnterPhase(EPhase.Charging);
        Hands.OnShown();

        var onSpawned = _onSpawned;
        _onSpawned = null;
        onSpawned?.Invoke();

        if (_phase == EPhase.Charging && !Destroyed)
        {
            if (IsInventoryOpen())
            {
                FirearmsAnimator.SetInventory(true);
            }

            _ = RunSession();
        }
    }

    private void BeginRemove()
    {
        EnterPhase(EPhase.Removing);
        BreakLoop();
        Hands.Hide();
    }

    private void FinishRemove()
    {
        EnterPhase(EPhase.Hidden);
        Hands.Reset();
        Hands.Clear();

        var onHidden = _onHidden;
        _onHidden = null;
        onHidden?.Invoke();
    }

    private void Publish()
    {
        Hands.Apply(_state, _magazine);
        if (_state != _publishedState)
        {
            _publishedState = _state;
            MagazineCharger.OnHandsChanged(_player, _state, _session.Ammo?.TemplateId.ToString());
        }
    }

    [HideFromIl2Cpp]
    private void EnterPhase(EPhase phase)
    {
        _phase = phase;
        _phaseTime = 0f;
    }
}
