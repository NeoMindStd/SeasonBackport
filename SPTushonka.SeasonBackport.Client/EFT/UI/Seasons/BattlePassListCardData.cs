namespace EFT.UI.Seasons;

internal sealed class BattlePassListCardData
{
    public string Id { get; init; }

    public int Completed { get; init; }

    public int Total { get; init; }

    public bool IsSelected { get; init; }

    public bool IsNew { get; init; }

    public bool HasProgressCount
    {
        get { return Total > 0; }
    }

    public bool IsAllRewardsReceived
    {
        get { return Total > 0 && Completed >= Total; }
    }

    public EBattlePassCardStatus Status
    {
        get
        {
            if (IsSelected)
            {
                return EBattlePassCardStatus.Active;
            }

            if (IsNew)
            {
                return EBattlePassCardStatus.New;
            }

            return IsAllRewardsReceived ? EBattlePassCardStatus.Completed : EBattlePassCardStatus.InProgress;
        }
    }
}
