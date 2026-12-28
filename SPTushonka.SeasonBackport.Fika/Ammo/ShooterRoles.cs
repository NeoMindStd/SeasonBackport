using Fika.Core.Main.Players;
using SPTushonka.SeasonBackport.AmmoEffects;

namespace SPTushonka.SeasonBackport.Fika.Ammo;

internal static class ShooterRoles
{
    // The role rules also count for the bots of the host
    public static void Enable()
    {
        CurrentHit.IsBot = player => player.IsAI || player is ObservedPlayer { IsObservedAI: true };
    }
}
