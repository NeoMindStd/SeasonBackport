namespace EFT.SeasonBP;

internal class BattlePassCardData
{
    public string Id { get; init; }

    public EBattlePassStatus Status { get; init; }

    public int Completed { get; init; }

    public int Total { get; init; }
}
