using Fika.Core.Networking.LiteNetLib.Utils;

namespace EFT.NextObservedPlayer;

internal sealed class MagazineChargeCommandMessage
{
    public string MagazineId;
    public bool IsUnload;
    public bool Active;
    public float Speed;
    public bool Break;
    public string AmmoTemplateId;

    public void SetState(MagazineChargeState state)
    {
        MagazineId = state.MagazineId;
        IsUnload = state.IsUnload;
        Active = state.Active;
        Speed = state.RoundTime;
        Break = state.Break;
    }

    public MagazineChargeState ToState()
    {
        return new MagazineChargeState(MagazineId, IsUnload, Active, Break, Speed);
    }

    public void Serialize(NetDataWriter writer)
    {
        writer.Put(MagazineId);
        writer.Put(IsUnload);
        writer.Put(Active);
        writer.Put(Speed);
        writer.Put(Break);
        writer.Put(AmmoTemplateId);
    }

    public void Deserialize(NetDataReader reader)
    {
        MagazineId = reader.GetString();
        IsUnload = reader.GetBool();
        Active = reader.GetBool();
        Speed = reader.GetFloat();
        Break = reader.GetBool();
        AmmoTemplateId = reader.GetString();
    }
}
