using EFT.NextObservedPlayer;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace SPTushonka.SeasonBackport.Fika.HitReactions;

internal struct HitReactionPacket : INetSerializable
{
    public int NetId;
    public ForceHitReactionCommandMessage Message;

    public readonly void Serialize(NetDataWriter writer)
    {
        writer.Put(NetId);
        Message.Serialize(writer);
    }

    public void Deserialize(NetDataReader reader)
    {
        NetId = reader.GetInt();
        Message = new ForceHitReactionCommandMessage();
        Message.Deserialize(reader);
    }
}
