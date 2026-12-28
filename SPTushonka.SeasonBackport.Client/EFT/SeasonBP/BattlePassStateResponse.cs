namespace EFT.SeasonBP;

internal class BattlePassStateResponse : BattlePassCardData
{
    public BattlePassData BattlePass { get; init; }

    public MongoID[] ObtainedRewardIds { get; init; }
}
