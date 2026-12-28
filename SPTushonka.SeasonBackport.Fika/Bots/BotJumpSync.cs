using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Networking.LiteNetLib;
using Fika.Core.Networking.Packets.Player;
using Fika.Core.Networking.Snapshotting;

namespace SPTushonka.SeasonBackport.Fika.Bots;

internal static class BotJumpSync
{
    public static void Send(FikaBot bot)
    {
        var packet = new BotJumpPacket { Time = NetworkTimeSync.NetworkTime, State = new PlayerStateData(bot, false) };
        FikaGlobals.NetworkManager.SendData(ref packet, DeliveryMethod.ReliableOrdered);
    }

    public static void Receive(BotJumpPacket packet)
    {
        var player = PacketHandlers.FindPlayer(packet.State.NetId);
        if (player == null)
        {
            return;
        }

        // The older positions would make him slide to the new one
        player.Snapshotter.Clear();
        player.Teleport(packet.State.Position);
        // Fika refuses positions with an older time, and some arrive after this packet
        player.Snapshotter.AddSnapshot(new PlayerStateSnapshot(in packet.State, packet.Time, NetworkTimeSync.NetworkTime));
    }
}
