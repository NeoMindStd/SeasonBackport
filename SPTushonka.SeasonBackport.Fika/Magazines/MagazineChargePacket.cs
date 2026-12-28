using EFT.NextObservedPlayer;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace SPTushonka.SeasonBackport.Fika.Magazines;

internal struct MagazineChargePacket : INetSerializable
{
    public int NetId;
    public MagazineChargeCommandMessage Message;

    public readonly void Serialize(NetDataWriter writer)
    {
        writer.Put(NetId);
        Message.Serialize(writer);
    }

    public void Deserialize(NetDataReader reader)
    {
        NetId = reader.GetInt();
        Message = new MagazineChargeCommandMessage();
        Message.Deserialize(reader);
    }
}
