using System.Collections.Generic;
using BepInEx.Unity.IL2CPP;
using EFT;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using SPTushonka.SeasonBackport.Json;

namespace SPTushonka.SeasonBackport.Perks;

internal static class PerkStats
{
    private const EPerkRuntimeStatId OverweightHighLimitOffset = (EPerkRuntimeStatId)22;
    private const EPerkRuntimeStatId PmcScavExitsCount = (EPerkRuntimeStatId)23;
    private const EPerkRuntimeStatId RepairMalfunctionWithoutExamine = (EPerkRuntimeStatId)24;
    private const EPerkRuntimeStatId DisableScavPlay = (EPerkRuntimeStatId)25;
    private const EPerkRuntimeStatId OverweightMidLimitOffset = (EPerkRuntimeStatId)26;

    private static readonly Dictionary<EPerkRuntimeStatId, string> Names = new()
    {
        [OverweightHighLimitOffset] = nameof(OverweightHighLimitOffset),
        [PmcScavExitsCount] = nameof(PmcScavExitsCount),
        [RepairMalfunctionWithoutExamine] = nameof(RepairMalfunctionWithoutExamine),
        [DisableScavPlay] = nameof(DisableScavPlay),
        [OverweightMidLimitOffset] = nameof(OverweightMidLimitOffset),
    };

    public static void Add()
    {
        // The first read makes the game create this table and fail on every name without a definition, so it comes before the new names
        var definitions = PerkRuntimeStatRegistry._definitions;

        EnumNames.Inject(Names);
        IL2CPPChainloader.Instance.Finished += () => EnumNames.Refresh(Names);

        PerkRuntimeStatRegistry._definitions = new Il2CppStructArray<PerkRuntimeStatDefinition>([
            .. definitions,
            PerkRuntimeStatDefinition.Numeric(OverweightHighLimitOffset, 0f),
            PerkRuntimeStatDefinition.Numeric(PmcScavExitsCount, 0f),
            PerkRuntimeStatDefinition.Bool(RepairMalfunctionWithoutExamine, false),
            PerkRuntimeStatDefinition.Bool(DisableScavPlay, false),
            PerkRuntimeStatDefinition.Numeric(OverweightMidLimitOffset, 0f),
        ]);
    }
}
