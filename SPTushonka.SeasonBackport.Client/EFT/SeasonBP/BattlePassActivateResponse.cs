using DocumentLimitsById = Il2CppSystem.Collections.Generic.Dictionary<EFT.MongoID, EFT.Profile.BattlePassDocumentLimitData>;

namespace EFT.SeasonBP;

internal sealed class BattlePassActivateResponse : BattlePassStateResponse
{
    public DocumentLimitsById DocumentLimits { get; init; }
}
