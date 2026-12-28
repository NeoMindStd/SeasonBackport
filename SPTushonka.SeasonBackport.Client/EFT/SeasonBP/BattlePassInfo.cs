namespace EFT.SeasonBP;

internal sealed class BattlePassInfo
{
    public BattlePassInfo(BattlePassCardData data)
    {
        Id = data.Id;
        Update(data);
    }

    public string Id { get; }

    public EBattlePassStatus Status { get; private set; }

    public int Completed { get; private set; }

    public int Total { get; private set; }

    public bool IsCurrent
    {
        get { return Status == EBattlePassStatus.Active; }
    }

    public void Update(BattlePassCardData data)
    {
        Status = data.Status;
        Completed = data.Completed;
        Total = data.Total;
    }
}
