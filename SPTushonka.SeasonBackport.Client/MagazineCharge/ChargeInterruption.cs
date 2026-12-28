using System;
using EFT;

namespace SPTushonka.SeasonBackport.MagazineCharge;

internal sealed class ChargeInterruption : IDisposable
{
    private readonly Player _player;
    private readonly Action _interrupted;
    private readonly PhysicalBase _physical;
    private readonly MovementContext _movement;
    private readonly Il2CppSystem.Action<bool> _onSprintChanged;
    private readonly MovementContext.OnStateChangeDelegate _onStateChanged;

    public ChargeInterruption(Player player, Action interrupted)
    {
        _player = player;
        _interrupted = interrupted;
        _physical = player.Physical;
        _movement = player.MovementContext;
        _onSprintChanged = new Action<bool>(OnSprintChanged);
        _onStateChanged = new Action<EPlayerState, EPlayerState>(OnStateChanged);
        _physical.add_OnSprintStateChangedEvent(_onSprintChanged);
        _movement.add_OnStateChanged(_onStateChanged);
        if (_physical.Sprinting || IsInterrupting(_movement.CurrentState.Name))
        {
            _interrupted();
        }
    }

    public void Dispose()
    {
        _physical.remove_OnSprintStateChangedEvent(_onSprintChanged);
        _movement.remove_OnStateChanged(_onStateChanged);
    }

    private void OnSprintChanged(bool isSprinting)
    {
        if (isSprinting)
        {
            _interrupted();
        }
    }

    private void OnStateChanged(EPlayerState previous, EPlayerState next)
    {
        if (IsInterrupting(next))
        {
            _interrupted();
        }
    }

    private bool IsInterrupting(EPlayerState state)
    {
        return state is EPlayerState.ProneMove or EPlayerState.Prone2Stand or EPlayerState.Transit2Prone || NeedsHands();
    }

    private bool NeedsHands()
    {
        var state = _player.MovementContext.CurrentState?.TryCast<VaultingMovementState>();
        if (state == null)
        {
            return false;
        }

        var moves = Comfort.Common.Singleton<GlobalConfiguration>.Instance.VaultingSettings.MovesSettings;
        if (state.TryCast<ClimbState>() != null)
        {
            return state.vaultingHeight >= moves.ClimbSettings.MaxWithoutHandHeight;
        }

        return state.TryCast<VaultState>() != null && state.vaultingHeight > moves.VaultSettings.MaxWithoutHandHeight;
    }
}
