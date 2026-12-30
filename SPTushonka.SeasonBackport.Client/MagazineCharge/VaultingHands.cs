using Comfort.Common;
using EFT;

namespace SPTushonka.SeasonBackport.MagazineCharge;

internal static class VaultingHands
{
    public static bool AreNeeded(VaultingMovementState state)
    {
        var moves = Singleton<GlobalConfiguration>.Instance.VaultingSettings.MovesSettings;
        if (state.TryCast<ClimbState>() != null)
        {
            return state.vaultingHeight >= moves.ClimbSettings.MaxWithoutHandHeight;
        }

        return state.TryCast<VaultState>() != null && state.vaultingHeight > moves.VaultSettings.MaxWithoutHandHeight;
    }
}
