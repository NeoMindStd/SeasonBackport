using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
using Comfort.Common;
using EFT.InventoryLogic;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Attributes;
using SPTushonka.SeasonBackport.MagazineCharge;
using OperationFactories = Il2CppSystem.Collections.Generic.Dictionary<
    Il2CppSystem.Type,
    EFT.Player.ItemHandsController.OperationFactoryDelegate
>;

namespace EFT;

internal sealed partial class MagazineChargeHandsController(IntPtr pointer)
    : MagazineHandsController(pointer),
        IMagazineChargeHandsController
{
    private MagazineChargeState _state;
    private MagazineChargeState _publishedState;
    private Magazine _magazine;
    private Ammo _ammo;
    private List<Magazine> _queue;
    private IDisposable _itemsLock;
    private IDisposable _previousLock;
    private CancellationTokenSource _cancellation;
    private Callback<IQuickUseItem> _onUsedCallback;
    private TaskCompletionSource<bool> _readySource;
    private Il2CppSystem.Action<bool> _onSprintStateChanged;
    private MovementContext.OnStateChangeDelegate _onMovementStateChanged;
    private bool _readyLatched;
    private bool _swapPending;
    private bool _sessionStarted;
    private bool _finished;
    private bool _restoreInvoked;
    private bool _weaponAppeared;
    private bool _weaponHidden;
    private bool _spawnCompleted;
    private bool _disposed;

    [HideFromIl2Cpp]
    public MagazineChargeState State => _state;

    [HideFromIl2Cpp]
    public Ammo QuickSlotSelectionItem => _ammo;

    internal string ChargeAmmoTemplateId { get; private set; }

    [HideFromIl2Cpp]
    private new MagazineChargeOperation CurrentOperation => CurrentHandsOperation?.TryCast<MagazineChargeOperation>();

    private bool Cancelled => _cancellation.IsCancellationRequested;

    private Player.PlayerInventoryController PlayerInventory
    {
        get { return _player.InventoryController.Cast<Player.PlayerInventoryController>(); }
    }

    [HideFromIl2Cpp]
    public static MagazineChargeHandsController CreateController(
        Player player,
        Magazine magazine,
        Ammo ammo,
        List<Magazine> queue,
        bool isUnload,
        float roundTime,
        IDisposable itemsLock
    )
    {
        var controller = Create<MagazineChargeHandsController>(player);
        controller._magazine = magazine;
        controller._ammo = ammo;
        controller._queue = queue;
        controller._itemsLock = itemsLock;
        controller._cancellation = new CancellationTokenSource();
        controller._state = new MagazineChargeState(magazine.Id, isUnload, true, false, roundTime);
        controller._publishedState = controller._state;
        controller.ChargeAmmoTemplateId = ammo?.TemplateId.ToString();
        controller.Hands.ShowPatron(ammo ?? magazine.Cartridges.Last);
        player.HandsChangedEventField?.Invoke(controller.Cast<IHandsController>());
        return controller;
    }

    public override OperationFactories GetOperationFactoryDelegates()
    {
        OperationFactories factories = new();
        factories.Add(Il2CppType.Of<SpawnOperation>(), new Func<Player.ObjectInHandsOperation>(() => new SpawnOperation(this)));
        factories.Add(Il2CppType.Of<ChargeOperation>(), new Func<Player.ObjectInHandsOperation>(() => new ChargeOperation(this)));
        factories.Add(
            Il2CppType.Of<RemoveMagazineOperation>(),
            new Func<Player.ObjectInHandsOperation>(() => new RemoveMagazineOperation(this))
        );
        return factories;
    }

    public override void Spawn(float animationSpeed, Il2CppSystem.Action callback)
    {
        FirearmsAnimator.SetAnimationSpeed(animationSpeed);
        InitiateOperation<SpawnOperation>().Start(callback);
    }

    public override void Drop(float animationSpeed, Il2CppSystem.Action callback, bool fastDrop, Item nextControllerItem = null)
    {
        if (!Destroyed)
        {
            Destroyed = true;
            Cancel();
        }

        CurrentOperation.HideWeapon(callback);
    }

    public override void Destroy()
    {
        _disposed = true;
        UnsubscribeMovement();
        Cancel();
        ReleaseLocks();
        SendBreak();
        ResetAnimator();
        base.Destroy();

        // These keep their il2cpp objects alive, and through them the whole raid
        _magazine = null;
        _ammo = null;
        _queue = null;
        _onUsedCallback = null;
    }

    public override void ManualUpdate(float deltaTime)
    {
        CurrentOperation?.Update(deltaTime);
    }

    public override void FastForwardCurrentState()
    {
        CurrentOperation.FastForward();
    }

    public override void FastForwardCurrentOutdatedState()
    {
        if (CurrentOperation.IsOutdate())
        {
            CurrentOperation.FastForward();
        }
    }

    public override void OnPlayerDead()
    {
        _finished = true;
        _restoreInvoked = true;
        _onUsedCallback = null;
        Cancel();
    }

    public override void SetInventoryOpened(bool opened)
    {
        CurrentOperation.SetInventoryOpened(opened);
        _player.CurrentManagedState?.OnInventory(opened);
    }

    public override bool IsInventoryOpen()
    {
        return FirearmsAnimator.IsInInventory;
    }

    public override void SetOnUsedCallback(Callback<IQuickUseItem> callback)
    {
        if (_restoreInvoked)
        {
            return;
        }

        _onUsedCallback = callback;
        if (_finished)
        {
            InvokeUsedCallback();
        }
    }

    public override Callback<IQuickUseItem> GetOnUsedCallback()
    {
        return _onUsedCallback;
    }

    public override void IEventsConsumerOnWeapIn()
    {
        _weaponAppeared = true;
        CurrentOperation.WeaponAppeared();
    }

    public override void IEventsConsumerOnWeapOut()
    {
        CurrentOperation.HideWeaponComplete();
    }

    public override void IEventsConsumerOnThirdAction(int IntParam)
    {
        TranslateAnimatorParameter(IntParam);
    }

    public override void IEventsConsumerOnMagShow()
    {
        Hands.ShowMagazine();
    }

    public override void IEventsConsumerOnMagHide()
    {
        Hands.HideMagazine();
    }

    [HideFromIl2Cpp]
    public void Remove()
    {
        Cancel();
    }

    [HideFromIl2Cpp]
    public void CheckAmmo()
    {
        if (_magazine == null || _finished || _player.PointOfView != EPointOfView.FirstPerson)
        {
            return;
        }

        _player.OnShowAmmoDetailsField?.Invoke(
            _magazine.Count,
            _magazine.MaxCount,
            Math.Max(_player.Profile.MagDrillsMastering, _magazine.CheckOverride),
            _magazine.Cartridges.Last?.Name.Localized(),
            false
        );
        _player.InventoryController.StrictCheckMagazine(_magazine, true);
    }

    [HideFromIl2Cpp]
    public bool IsSameCharge(Magazine magazine, bool isUnload)
    {
        return IsCharging() && _state.IsUnload == isUnload && _magazine.Pointer == magazine.Pointer;
    }

    [HideFromIl2Cpp]
    public bool IsLoadingWith(Ammo ammo)
    {
        return IsCharging() && !_state.IsUnload && _ammo.Pointer == ammo.Pointer;
    }

    [HideFromIl2Cpp]
    public bool Involves(Item item)
    {
        return item != null
            && _magazine != null
            && (item.Pointer == _ammo?.Pointer || item.Pointer == _magazine.Pointer || item.IsChildOf(_magazine));
    }

    public bool IsCharging()
    {
        return !_finished && !Cancelled;
    }

    public void Cancel()
    {
        if (_cancellation == null || Cancelled)
        {
            return;
        }

        _cancellation.Cancel();
        ReleaseReady();
        if (!_sessionStarted)
        {
            HandleExceptions(FinishSession(true));
        }
    }

    private void SignalReady()
    {
        if (_readySource == null)
        {
            _readyLatched = true;
            return;
        }

        var readySource = _readySource;
        _readySource = null;
        readySource.TrySetResult(true);
    }

    private void ReleaseReady()
    {
        var readySource = _readySource;
        _readySource = null;
        _readyLatched = false;
        readySource?.TrySetResult(false);
    }

    private void BeginSession()
    {
        if (_queue != null && !_sessionStarted && IsCharging())
        {
            _sessionStarted = true;
            HandleExceptions(RunSession());
        }
    }

    [HideFromIl2Cpp]
    private async Task RunSession()
    {
        var interrupted = true;
        SubscribeMovement();
        try
        {
            if (Cancelled)
            {
                return;
            }

            interrupted = _state.IsUnload ? !await RunUnload() : !await RunLoad();
        }
        finally
        {
            UnsubscribeMovement();
            await FinishSession(interrupted || Cancelled);
        }
    }

    [HideFromIl2Cpp]
    private async Task<bool> RunLoad()
    {
        var inventory = PlayerInventory;
        MagazineProcessOwner owner = new() { Token = _cancellation.Token, RoundTimeChanged = SetRoundTime };
        for (var i = 0; i < _queue.Count; i++)
        {
            var magazine = _queue[i];
            var count = Math.Min(_ammo.StackObjectsCount, magazine.MaxCount - magazine.Count);
            if (count <= 0)
            {
                continue;
            }

            if (magazine != _magazine)
            {
                if (!inventory.CanChargeMagazine(magazine, _ammo))
                {
                    continue;
                }

                SwitchMagazine(magazine);
            }

            if (_swapPending && !await WaitReady())
            {
                return false;
            }

            SetRoundTime(inventory.GetMagazineRoundTime(magazine, false));
            var next = FindNextMagazine(i, magazine, count);
            owner.RoundStarted = isLast =>
            {
                if (!isLast)
                {
                    return;
                }

                if (next == null)
                {
                    StopLoop();
                }
                else
                {
                    SwitchMagazine(next);
                }
            };

            var isLoaded = await inventory.RunLoadMagazine(_ammo, magazine, count, false, owner);
            _previousLock?.Dispose();
            _previousLock = null;
            if (!isLoaded || Cancelled)
            {
                return false;
            }
        }

        return true;
    }

    [HideFromIl2Cpp]
    private async Task<bool> RunUnload()
    {
        MagazineProcessOwner owner = new()
        {
            Token = _cancellation.Token,
            RoundTimeChanged = SetRoundTime,
            RoundStarted = isLast =>
            {
                if (isLast)
                {
                    StopLoop();
                }
            },
        };
        return await PlayerInventory.RunUnloadMagazine(_magazine, owner) && !Cancelled;
    }

    [HideFromIl2Cpp]
    private Magazine FindNextMagazine(int index, Magazine magazine, int count)
    {
        if (_ammo.StackObjectsCount <= count || magazine.Count + count < magazine.MaxCount)
        {
            return null;
        }

        var inventory = PlayerInventory;
        for (var i = index + 1; i < _queue.Count; i++)
        {
            if (inventory.CanChargeMagazine(_queue[i], _ammo))
            {
                return _queue[i];
            }
        }

        return null;
    }

    [HideFromIl2Cpp]
    private void SwitchMagazine(Magazine magazine)
    {
        _magazine = magazine;
        _state = _state with { MagazineId = magazine.Id };
        _readyLatched = false;
        _swapPending = true;
        _previousLock?.Dispose();
        _previousLock = _itemsLock;
        _itemsLock = PlayerInventory.LockItems(magazine, _ammo);
        Publish();
    }

    private void StopLoop()
    {
        _state = _state with { Active = false };
        Publish();
    }

    private void SetRoundTime(float roundTime)
    {
        _state = _state with { RoundTime = roundTime };
        Publish();
    }

    [HideFromIl2Cpp]
    private async Task<bool> WaitReady()
    {
        _swapPending = false;
        if (_readyLatched)
        {
            _readyLatched = false;
            return true;
        }

        if (Cancelled)
        {
            return false;
        }

        _readySource = new TaskCompletionSource<bool>();
        return await _readySource.Task && !Cancelled;
    }

    private void Publish()
    {
        if (_disposed)
        {
            return;
        }

        ApplyAnimation();
        if (_queue != null && !Destroyed && _state != _publishedState)
        {
            _publishedState = _state;
            MagazineCharger.SendMagazineChargeState(_player, _state, ChargeAmmoTemplateId);
        }
    }

    private void SendBreak()
    {
        if (_publishedState.Active)
        {
            _publishedState = _state with { Active = false, Break = true };
            MagazineCharger.SendMagazineChargeState(_player, _publishedState, ChargeAmmoTemplateId);
        }
    }

    [HideFromIl2Cpp]
    private async Task FinishSession(bool interrupted)
    {
        if (_finished)
        {
            return;
        }

        _finished = true;
        if (_disposed)
        {
            return;
        }

        ReleaseLocks();
        if (interrupted)
        {
            _state = _state with { Active = false, Break = true };
            Publish();
            await Task.Yield();
        }

        TryRestoreAfterFinish();
    }

    private void TryRestoreAfterFinish()
    {
        if (_finished && !_disposed && !Destroyed)
        {
            InvokeUsedCallback();
        }
    }

    private void ReleaseLocks()
    {
        _itemsLock?.Dispose();
        _itemsLock = null;
        _previousLock?.Dispose();
        _previousLock = null;
    }

    private void InvokeUsedCallback()
    {
        if (_restoreInvoked || !_spawnCompleted)
        {
            return;
        }

        var callback = _onUsedCallback;
        _onUsedCallback = null;
        if (callback != null)
        {
            _restoreInvoked = true;
            callback.Invoke(this);
        }
    }

    private void SubscribeMovement()
    {
        _onSprintStateChanged = new Action<bool>(SprintStateChanged);
        _onMovementStateChanged = new Action<EPlayerState, EPlayerState>(MovementStateChanged);
        _player.Physical.add_OnSprintStateChangedEvent(_onSprintStateChanged);
        _player.MovementContext.add_OnStateChanged(_onMovementStateChanged);
        if (_player.Physical.Sprinting || IsBreakState(_player.MovementContext.CurrentState))
        {
            Cancel();
        }
    }

    private void UnsubscribeMovement()
    {
        if (_onSprintStateChanged == null)
        {
            return;
        }

        _player.Physical.remove_OnSprintStateChangedEvent(_onSprintStateChanged);
        _player.MovementContext.remove_OnStateChanged(_onMovementStateChanged);
        _onSprintStateChanged = null;
        _onMovementStateChanged = null;
    }

    private void SprintStateChanged(bool isSprinting)
    {
        if (isSprinting)
        {
            Cancel();
        }
    }

    private void MovementStateChanged(EPlayerState previousState, EPlayerState nextState)
    {
        if (IsBreakState(_player.MovementContext.CurrentState))
        {
            Cancel();
        }
    }

    private static bool IsBreakState(BaseMovementState state)
    {
        if (state == null)
        {
            return false;
        }

        var vaulting = state.TryCast<VaultingMovementState>();
        return vaulting != null
            ? VaultingHands.AreNeeded(vaulting)
            : state.Name is EPlayerState.ProneMove or EPlayerState.Prone2Stand or EPlayerState.Transit2Prone;
    }

    private void ResetAnimator()
    {
        if (Hands == null)
        {
            return;
        }

        Hands.Reset();
        FirearmsAnimator.SetInventory(false);
        FirearmsAnimator.SetAnimationSpeed(1f);
    }

    private void ApplyAnimation()
    {
        Hands.Apply(_state, _magazine);
    }

    private void StartHideAnimation()
    {
        _state = _state with { Active = false, Break = true };
        ApplyAnimation();
        SendBreak();
        FirearmsAnimator.SetActiveParam(false, true);
    }

    [HideFromIl2Cpp]
    private static async void HandleExceptions(Task task)
    {
        try
        {
            await task;
        }
        catch (Exception ex)
        {
            MagazineChargeFeature.Log.LogError(ex);
        }
    }
}
