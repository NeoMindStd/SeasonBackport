using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Comfort.Common;
using EFT;
using EFT.InventoryLogic;
using EFT.UI;
using SPTushonka.Reflection.Il2Cpp;

namespace SPTushonka.SeasonBackport.MagazineCharge;

internal sealed class ChargeSession
{
    private readonly Player.PlayerInventoryController _inventory;
    private int _index = -1;
    private int _targetCount;
    private bool _isFirstRound;

    public ChargeSession(Player.PlayerInventoryController inventory, Ammo ammo, List<Magazine> magazines)
    {
        _inventory = inventory;
        Ammo = ammo;
        Magazines = magazines;
    }

    public ChargeSession(Player.PlayerInventoryController inventory, Magazine magazine)
    {
        _inventory = inventory;
        Magazines = [magazine];
        IsUnload = true;
    }

    public Ammo Ammo { get; }

    public List<Magazine> Magazines { get; }

    public bool IsUnload { get; }

    public Magazine Magazine { get; private set; }

    /// <summary>
    ///     The magazine after the current one, null when the current one is the last
    /// </summary>
    public Magazine NextMagazine { get; private set; }

    public bool IsCancelled { get; private set; }

    public bool IsProcessRunning { get; private set; }

    /// <summary>
    ///     The time before the next round, null until the first one
    /// </summary>
    public Il2CppSystem.Threading.Tasks.Task RoundWait { get; set; }

    /// <summary>
    ///     True while a round changes its place, which the lock has to allow
    /// </summary>
    public bool IsMovingRound => IsProcessRunning && RoundWait?.IsCompleted == true;

    public bool IsOnLastRound
    {
        get { return IsProcessRunning && Magazine.Count == (IsUnload ? 1 : _targetCount - 1); }
    }

    public bool Owns(InventoryController inventory)
    {
        return _inventory.Pointer == inventory.Pointer;
    }

    public bool Uses(Item item)
    {
        if (item == null)
        {
            return false;
        }

        return item.Pointer == Ammo?.Pointer || (Magazine != null && (item.Pointer == Magazine.Pointer || item.IsChildOf(Magazine)));
    }

    public bool TakeFirstRound()
    {
        var isFirstRound = _isFirstRound;
        _isFirstRound = false;
        return isFirstRound;
    }

    public bool Locks(Item item)
    {
        var magazine = Magazine ?? Magazines[0];
        return item.Pointer == Ammo?.Pointer || item.Pointer == magazine.Pointer || item.IsChildOf(magazine);
    }

    public float GetRoundTime(Magazine magazine)
    {
        var skills = _inventory.Profile.Skills;
        var config = Singleton<GlobalConfiguration>.Instance;
        var bonus = IsUnload ? skills.MagDrillsUnloadSpeed.Value : skills.MagDrillsLoadSpeed.Value;
        var baseTime = IsUnload ? config.BaseUnloadTime : config.BaseLoadTime;
        return baseTime * (100f - bonus + magazine.LoadUnloadModifier) / 100f;
    }

    public float GetCurrentRoundTime(float fallback)
    {
        var process = IsProcessRunning ? _inventory._loadProcess?.TryCast<Player.PlayerInventoryController.LoadMagazineProcess>() : null;
        return process == null ? fallback : process._cooldown;
    }

    public void Cancel()
    {
        if (IsCancelled)
        {
            return;
        }

        IsCancelled = true;
        if (IsProcessRunning)
        {
            // A load that still waits for its turn only stops through the lock
            _inventory.SetNextProcessLocked(true);
            _inventory.TryStopLoadProcess(Magazine);
        }
    }

    public async Task Run(Func<Magazine, Task> prepareHands)
    {
        while (MoveNext())
        {
            await prepareHands(Magazine);
            if (IsCancelled || !await ProcessMagazine())
            {
                return;
            }
        }
    }

    private bool MoveNext()
    {
        if (IsCancelled)
        {
            return false;
        }

        _index = FindNext();
        Magazine = _index < 0 ? null : Magazines[_index];
        return Magazine != null;
    }

    private int FindNext()
    {
        for (var i = _index + 1; i < Magazines.Count; i++)
        {
            if (IsUnload || ChargeableMagazines.CanTake(_inventory, Magazines[i], Ammo))
            {
                return i;
            }
        }

        return -1;
    }

    private Magazine FindNextMagazine(int rounds)
    {
        var index = Ammo.StackObjectsCount > rounds ? FindNext() : -1;
        return index < 0 ? null : Magazines[index];
    }

    private async Task<bool> ProcessMagazine()
    {
        _inventory.StopProcesses();
        try
        {
            IsProcessRunning = true;
            _isFirstRound = true;
            RoundWait = null;
            _inventory.SetNextProcessLocked(false);

            if (IsUnload)
            {
                await StartUnload();
                return Magazine.Count == 0;
            }

            var rounds = Math.Min(Ammo.StackObjectsCount, ChargeableMagazines.MissingRounds(Magazine));
            _targetCount = Magazine.Count + rounds;
            // A round on its way locks the ammo, and a magazine that could be next looks unusable then
            NextMagazine = FindNextMagazine(rounds);
            await StartLoad(rounds);
            return Magazine.Count == _targetCount;
        }
        finally
        {
            IsProcessRunning = false;
            _inventory.SetNextProcessLocked(!IsInventoryOpen());
        }
    }

    private Task StartLoad(int rounds)
    {
        using (new ItemsLockBypass())
        {
            return _inventory.LoadMagazine(Ammo, Magazine, rounds, false).AsManaged();
        }
    }

    private Task StartUnload()
    {
        using (new ItemsLockBypass())
        {
            return _inventory.UnloadMagazine(Magazine, false).AsManaged();
        }
    }

    private static bool IsInventoryOpen()
    {
        var ui = MonoBehaviourSingleton<CommonUI>.Instance;
        return ui != null && ui.InventoryScreen != null && ui.InventoryScreen.isActiveAndEnabled;
    }
}
