using System;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace SPTushonka.SeasonBackport.Fika;

internal static class PacketHandlers
{
    public static void Register<T>(IFikaNetworkManager manager, Action<T> handle)
        where T : struct, INetSerializable
    {
        manager.RegisterPacket<T>(packet =>
        {
            try
            {
                handle(packet);
            }
            catch (Exception ex)
            {
                // Fika drops all packets behind one that throws
                CoopSupport.Log.LogError(ex);
            }
        });
    }

    public static FikaPlayer FindPlayer(int netId)
    {
        var handler = FikaGlobals.NetworkManager?.CoopHandler;
        return handler != null && handler.Players.TryGetValue(netId, out var player) ? player : null;
    }
}
