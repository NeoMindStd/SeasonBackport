using System.Collections.Generic;
using EFT;
using EFT.NextObservedPlayer;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Modding;
using Fika.Core.Modding.Events;
using Fika.Core.Networking.LiteNetLib;
using Il2CppInterop.Runtime.Injection;
using SPTushonka.SeasonBackport.MagazineCharge;

namespace SPTushonka.SeasonBackport.Fika.Magazines;

internal static class MagazineSync
{
    // Players who are charging, for everybody who joins or sees them later
    private static readonly Dictionary<int, MagazineChargePacket> Charging = [];

    public static void Enable()
    {
        ClassInjector.RegisterTypeInIl2Cpp<ObservedPlayerMagazineChargeHandsController>();
        MagazineCharger.HandsChanged += Send;
        FikaEventDispatcher.SubscribeEvent<PeerConnectedEvent>(SendAll);
    }

    public static void Reset()
    {
        Charging.Clear();
    }

    public static bool IsCharging(ObservedPlayer player)
    {
        return Charging.ContainsKey(player.NetId);
    }

    public static void ShowLast(ObservedPlayer player)
    {
        Show(player, Charging[player.NetId].Message);
    }

    public static void Receive(MagazineChargePacket packet)
    {
        Remember(packet);
        if (PacketHandlers.FindPlayer(packet.NetId) is ObservedPlayer player)
        {
            Show(player, packet.Message);
        }
    }

    private static void Send(Player player, MagazineChargeState state, string ammoTemplateId)
    {
        if (FikaGlobals.NetworkManager == null || player is not FikaPlayer fikaPlayer)
        {
            return;
        }

        var message = new MagazineChargeCommandMessage { AmmoTemplateId = ammoTemplateId };
        message.SetState(state);
        var packet = new MagazineChargePacket { NetId = fikaPlayer.NetId, Message = message };
        Remember(packet);
        FikaGlobals.NetworkManager.SendData(ref packet, DeliveryMethod.ReliableOrdered, true);
    }

    private static void SendAll(PeerConnectedEvent connected)
    {
        if (!FikaBackendUtils.IsServer)
        {
            return;
        }

        foreach (var charging in Charging.Values)
        {
            var packet = charging;
            connected.NetworkManager.SendDataToPeer(ref packet, DeliveryMethod.ReliableOrdered, connected.Peer);
        }
    }

    private static void Remember(MagazineChargePacket packet)
    {
        if (packet.Message.Active)
        {
            Charging[packet.NetId] = packet;
        }
        else
        {
            Charging.Remove(packet.NetId);
        }
    }

    private static void Show(ObservedPlayer player, MagazineChargeCommandMessage message)
    {
        if (player.HandsController is ObservedPlayerMagazineChargeHandsController hands)
        {
            hands.ExecuteMessage(message);
        }
        else if (message.Active && MagazineHandsController.IsAvailable && player.HealthController.IsAlive)
        {
            ObservedPlayerMagazineChargeHandsController.Take(player, message);
        }
    }
}
