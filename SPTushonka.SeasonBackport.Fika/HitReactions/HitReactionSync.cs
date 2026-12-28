using EFT;
using EFT.BodyHitReactions;
using EFT.NextObservedPlayer;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Networking.LiteNetLib;
using SPTushonka.SeasonBackport.BodyHitReactions;
using SPTushonka.SeasonBackport.Povodyr;

namespace SPTushonka.SeasonBackport.Fika.HitReactions;

internal static class HitReactionSync
{
    public static void Enable()
    {
        HitReactionsRaid.Forced += Send;
        FikaPlayer.OnPlayerSpawned += AddObservedBot;
    }

    public static void Receive(HitReactionPacket packet)
    {
        var player = PacketHandlers.FindPlayer(packet.NetId);
        var message = packet.Message;
        if (player != null)
        {
            HitReactionsRaid.Current?.Force(player, message.ReactionId, message.ColliderType, message.Penetrated);
        }
    }

    private static void Send(Player player, EBodyHitReactionId id, EBodyPartColliderType colliderType, bool penetrated)
    {
        if (!FikaBackendUtils.IsServer || FikaGlobals.NetworkManager == null || player is not FikaBot bot)
        {
            return;
        }

        var packet = new HitReactionPacket
        {
            NetId = bot.NetId,
            Message = new ForceHitReactionCommandMessage
            {
                ReactionId = id,
                ColliderType = colliderType,
                Penetrated = penetrated,
            },
        };
        FikaGlobals.NetworkManager.SendData(ref packet, DeliveryMethod.ReliableOrdered);
    }

    private static void AddObservedBot(FikaPlayer player)
    {
        if (player.IsObservedAI)
        {
            HitReactionsRaid.Add(player);
            PhantomEyesRaid.Add(player);
        }
    }
}
