using System.Collections.Generic;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace SPTushonka.SeasonBackport.Fika.Documents;

internal struct DocumentChoicePacket : INetSerializable
{
    public int NetId;
    public string PassId;
    public List<string> TemplateIds;
    public int Remaining;

    public readonly void Serialize(NetDataWriter writer)
    {
        writer.Put(NetId);
        writer.Put(PassId);
        writer.Put(TemplateIds.Count);
        foreach (var templateId in TemplateIds)
        {
            writer.Put(templateId);
        }

        writer.Put(Remaining);
    }

    public void Deserialize(NetDataReader reader)
    {
        NetId = reader.GetInt();
        PassId = reader.GetString();
        TemplateIds = [];
        var count = reader.GetInt();
        for (var i = 0; i < count; i++)
        {
            TemplateIds.Add(reader.GetString());
        }

        Remaining = reader.GetInt();
    }
}
