using Comfort.Common;
using EFT;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Networking.LiteNetLib;

namespace SPTushonka.SeasonBackport.Fika.Bots;

internal static class BotGrenadeSync
{
    public static void Enable()
    {
        BotGrenadeSpawner.Spawned += Send;
    }

    public static void Receive(BotGrenadePacket packet)
    {
        var player = PacketHandlers.FindPlayer(packet.NetId);
        if (player == null)
        {
            return;
        }

        var world = Singleton<GameWorld>.Instance;
        var grenade = world.GrenadeFactory.CreateObservedGrenade(
            packet.ItemId,
            packet.TemplateId,
            packet.Position,
            packet.Rotation,
            packet.Velocity,
            player.RaidId,
            0f,
            true
        );
        world.RegisterGrenade(grenade);
    }

    private static void Send(Player player, Grenade grenade)
    {
        if (FikaGlobals.NetworkManager == null || player is not FikaBot bot)
        {
            return;
        }

        var item = grenade.WeaponSource;
        var packet = new BotGrenadePacket
        {
            NetId = bot.NetId,
            ItemId = item.Id,
            TemplateId = item.TemplateId.ToString(),
            Position = grenade.transform.position,
            Rotation = grenade.transform.rotation,
            Velocity = grenade.Rigidbody.linearVelocity,
        };
        FikaGlobals.NetworkManager.SendData(ref packet, DeliveryMethod.ReliableOrdered);
    }
}
