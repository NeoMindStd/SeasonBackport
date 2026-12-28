using Fika.Core.Networking.LiteNetLib.Utils;
using SPTushonka.SeasonBackport.ItemModes;

namespace SPTushonka.SeasonBackport.Fika;

internal struct ItemModePacket : INetSerializable
{
    public int NetId;
    public bool IsOver;
    public ModeSound Sound;

    public readonly void Serialize(NetDataWriter writer)
    {
        writer.Put(NetId);
        writer.Put(IsOver);
        writer.Put((byte)Sound);
    }

    public void Deserialize(NetDataReader reader)
    {
        NetId = reader.GetInt();
        IsOver = reader.GetBool();
        Sound = (ModeSound)reader.GetByte();
    }
}
