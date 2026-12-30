using System;
using System.Threading;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;

namespace SPTushonka.SeasonBackport.MagazineCharge;

internal sealed class MagazineProcess : IDisposable
{
    private static MagazineProcess _running;

    private readonly Player.PlayerInventoryController _inventory;
    private readonly Magazine _magazine;
    private readonly int _targetCount;
    private readonly MagazineProcessOwner _owner;
    private readonly Il2CppSystem.Action<RefreshItemEventArgs> _onItemRefreshed;
    private readonly CancellationTokenRegistration _cancellation;
    private Func<float> _getRoundTime;
    private ItemsLockBypass _lockBypass;
    private int _count;
    private bool _hasStarted;

    public MagazineProcess(Player.PlayerInventoryController inventory, Magazine magazine, int targetCount, MagazineProcessOwner owner)
    {
        _inventory = inventory;
        _magazine = magazine;
        _count = magazine.Count;
        _targetCount = targetCount;
        _owner = owner;
        _onItemRefreshed = new Action<RefreshItemEventArgs>(OnItemRefreshed);
        _inventory.add_RefreshItemEvent(_onItemRefreshed);
        _inventory.SetNextProcessLocked(false);
        _cancellation = owner.Token.Register(Stop);
        _running = this;
    }

    public static bool IsRunning => _running != null;

    public static bool Owns(InventoryController inventory)
    {
        return _running != null && _running._inventory.Pointer == inventory.Pointer;
    }

    public static bool IsFirstRound(InventoryController inventory)
    {
        return Owns(inventory) && !_running._hasStarted;
    }

    public static void OnRoundWait(InventoryController inventory, Func<float> getRoundTime)
    {
        if (Owns(inventory))
        {
            _running.OnRoundWait(getRoundTime);
        }
    }

    public void Dispose()
    {
        _running = null;
        _cancellation.Dispose();
        _inventory.remove_RefreshItemEvent(_onItemRefreshed);
        _inventory.SetNextProcessLocked(!IsInventoryOpen());
        _lockBypass?.Dispose();
    }

    private void OnRoundWait(Func<float> getRoundTime)
    {
        // The game starts to wait for the next round right before it moves the current one
        if (_hasStarted)
        {
            _lockBypass ??= new ItemsLockBypass();
            return;
        }

        _hasStarted = true;
        _getRoundTime = getRoundTime;
        StartRound();
    }

    private void OnItemRefreshed(RefreshItemEventArgs args)
    {
        if (!_hasStarted || args.Item.Pointer != _magazine.Pointer || _magazine.Count == _count)
        {
            return;
        }

        _lockBypass?.Dispose();
        _lockBypass = null;
        _count = _magazine.Count;
        _owner.RoundTimeChanged?.Invoke(_getRoundTime());
        if (_count != _targetCount && !_owner.Token.IsCancellationRequested)
        {
            StartRound();
        }
    }

    private void StartRound()
    {
        _owner.RoundStarted?.Invoke(Math.Abs(_targetCount - _count) == 1);
    }

    private void Stop()
    {
        // A load that still waits for its turn only stops through the lock
        _inventory.SetNextProcessLocked(true);
        _inventory.TryStopLoadProcess(_magazine);
    }

    private static bool IsInventoryOpen()
    {
        var ui = MonoBehaviourSingleton<CommonUI>.Instance;
        return ui != null && ui.InventoryScreen != null && ui.InventoryScreen.isActiveAndEnabled;
    }
}
