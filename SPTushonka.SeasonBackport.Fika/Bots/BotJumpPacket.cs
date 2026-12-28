using Fika.Core.Networking.LiteNetLib.Utils;
using Fika.Core.Networking.Packets.Player;

namespace SPTushonka.SeasonBackport.Fika.Bots;

internal struct BotJumpPacket : INetSerializable
{
    public double Time;
    public PlayerStateData State;

    public readonly void Serialize(NetDataWriter writer)
    {
        writer.Put(Time);
        writer.PutUnmanaged(State);
    }

    public void Deserialize(NetDataReader reader)
    {
        Time = reader.GetDouble();
        State = reader.GetUnmanaged<PlayerStateData>();
    }
}
