using System.Collections.Generic;
using EFT;
using EFT.InventoryLogic;
using Fika.Core.Main.Players;
using Fika.Core.Main.Utils;
using Fika.Core.Networking;
using Fika.Core.Networking.LiteNetLib;
using Fika.Core.Networking.LiteNetLib.Utils;
using SPTushonka.SeasonBackport.ItemModes;
using FirearmController = EFT.Player.FirearmController;

namespace SPTushonka.SeasonBackport.Fika;

internal static class ItemModeSync
{
    private static readonly Dictionary<int, FirearmController> Changing = [];

    public static void Enable()
    {
        ItemModeSwitcher.HeldItemChanging += player => Send(player, false, ModeSound.None);
        ItemModeSwitcher.HeldItemChanged += (player, sound) => Send(player, true, sound);

        EFTSerializationExtensions.RegisterPolymorphicType<SetFireModeOperationDescriptor>(WriteFireMode, ReadFireMode);
        EFTSerializationExtensions.RegisterPolymorphicType<SetSightModeOperationDescriptor>(WriteSightMode, ReadSightMode);
        EFTSerializationExtensions.RegisterPolymorphicType<SetLightStateOperationDescriptor>(WriteLightState, ReadLightState);
    }

    public static void Reset()
    {
        Changing.Clear();
    }

    public static void Receive(ItemModePacket packet)
    {
        if (PacketHandlers.FindPlayer(packet.NetId) is not ObservedPlayer player)
        {
            return;
        }

        if (packet.IsOver)
        {
            if (Changing.Remove(packet.NetId, out var changed))
            {
                ItemModeSwitcher.EndChange(player, changed, packet.Sound);
            }
        }
        else if (player.HandsController is FirearmController firearm)
        {
            Changing[packet.NetId] = firearm;
            ItemModeSwitcher.BeginChange(firearm);
        }
    }

    // Fika's own packet with the mode goes out between the two packets of a change
    private static void Send(Player player, bool isOver, ModeSound sound)
    {
        if (FikaGlobals.NetworkManager == null || player is not FikaPlayer fikaPlayer)
        {
            return;
        }

        var packet = new ItemModePacket
        {
            NetId = fikaPlayer.NetId,
            IsOver = isOver,
            Sound = sound,
        };
        FikaGlobals.NetworkManager.SendData(ref packet, DeliveryMethod.ReliableOrdered, true);
    }

    private static void WriteFireMode(NetDataWriter writer, SetFireModeOperationDescriptor descriptor)
    {
        WriteHead(writer, descriptor, descriptor.ItemId);
        writer.Put((byte)descriptor.FireMode);
    }

    private static SetFireModeOperationDescriptor ReadFireMode(NetDataReader reader)
    {
        return new SetFireModeOperationDescriptor
        {
            OperationId = reader.GetUShort(),
            OwnerId = reader.GetMongoID(),
            ItemId = reader.GetString(),
            FireMode = (Weapon.EFireMode)reader.GetByte(),
        };
    }

    private static void WriteSightMode(NetDataWriter writer, SetSightModeOperationDescriptor descriptor)
    {
        WriteHead(writer, descriptor, descriptor.ItemId);
        writer.Put(descriptor.ScopeIndex);
        writer.Put(descriptor.Mode);
    }

    private static SetSightModeOperationDescriptor ReadSightMode(NetDataReader reader)
    {
        return new SetSightModeOperationDescriptor
        {
            OperationId = reader.GetUShort(),
            OwnerId = reader.GetMongoID(),
            ItemId = reader.GetString(),
            ScopeIndex = reader.GetInt(),
            Mode = reader.GetInt(),
        };
    }

    private static void WriteLightState(NetDataWriter writer, SetLightStateOperationDescriptor descriptor)
    {
        WriteHead(writer, descriptor, descriptor.ItemId);
        writer.Put(descriptor.IsActive);
        writer.Put(descriptor.SelectedMode);
    }

    private static SetLightStateOperationDescriptor ReadLightState(NetDataReader reader)
    {
        return new SetLightStateOperationDescriptor
        {
            OperationId = reader.GetUShort(),
            OwnerId = reader.GetMongoID(),
            ItemId = reader.GetString(),
            IsActive = reader.GetBool(),
            SelectedMode = reader.GetInt(),
        };
    }

    private static void WriteHead(NetDataWriter writer, InventoryOperationDescriptor descriptor, string itemId)
    {
        writer.Put(descriptor.OperationId);
        writer.PutMongoID(descriptor.OwnerId);
        writer.Put(itemId);
    }
}
