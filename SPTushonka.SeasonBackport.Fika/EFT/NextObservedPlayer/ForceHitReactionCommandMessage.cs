using EFT.BodyHitReactions;
using Fika.Core.Networking.LiteNetLib.Utils;

namespace EFT.NextObservedPlayer;

internal sealed class ForceHitReactionCommandMessage
{
    public EBodyHitReactionId ReactionId;
    public EBodyPartColliderType ColliderType;
    public bool Penetrated;

    public void Serialize(NetDataWriter writer)
    {
        writer.Put((byte)ReactionId);
        writer.Put((int)ColliderType);
        writer.Put(Penetrated);
    }

    public void Deserialize(NetDataReader reader)
    {
        ReactionId = (EBodyHitReactionId)reader.GetByte();
        ColliderType = (EBodyPartColliderType)reader.GetInt();
        Penetrated = reader.GetBool();
    }
}
