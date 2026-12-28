namespace EFT.SeasonBP;

internal sealed class BattlePassListResponse
{
    public string SelectedBattlePassId { get; init; }

    public BattlePassCardData[] BattlePasses { get; init; }
}
