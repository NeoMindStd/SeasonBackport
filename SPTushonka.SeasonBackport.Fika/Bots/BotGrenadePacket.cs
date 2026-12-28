using Fika.Core.Networking.LiteNetLib.Utils;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Fika.Bots;

internal struct BotGrenadePacket : INetSerializable
{
    public int NetId;
    public string ItemId;
    public string TemplateId;
    public Vector3 Position;
    public Quaternion Rotation;
    public Vector3 Velocity;

    public readonly void Serialize(NetDataWriter writer)
    {
        writer.Put(NetId);
        writer.Put(ItemId);
        writer.Put(TemplateId);
        writer.PutUnmanaged(Position);
        writer.PutUnmanaged(Rotation);
        writer.PutUnmanaged(Velocity);
    }

    public void Deserialize(NetDataReader reader)
    {
        NetId = reader.GetInt();
        ItemId = reader.GetString();
        TemplateId = reader.GetString();
        Position = reader.GetUnmanaged<Vector3>();
        Rotation = reader.GetUnmanaged<Quaternion>();
        Velocity = reader.GetUnmanaged<Vector3>();
    }
}
