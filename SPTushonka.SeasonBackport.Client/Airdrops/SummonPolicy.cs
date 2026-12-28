using System;
using Comfort.Common;
using EFT;
using SPTushonka.SeasonBackport.Json;

namespace SPTushonka.SeasonBackport.Airdrops;

internal sealed record SummonPolicy(
    bool FlareEnabled,
    bool AutoDropEnabled,
    int? CooldownSeconds,
    int? MinPlayers,
    string[] AllowedLocationIds
)
{
    public static SummonPolicy Current { get; private set; } = new(true, true, null, null, []);

    public static void Watch()
    {
        ExtraFields.Watch<GlobalConfiguration.AirdropSettings>(
            nameof(FlareEnabled),
            nameof(AutoDropEnabled),
            nameof(CooldownSeconds),
            nameof(MinPlayers),
            nameof(AllowedLocationIds)
        );
    }

    public static void Update()
    {
        var settings = Singleton<GlobalConfiguration>.Instance.Airdrop;
        Current = new SummonPolicy(
            ExtraFields.Read<bool?>(settings, nameof(FlareEnabled)) ?? true,
            ExtraFields.Read<bool?>(settings, nameof(AutoDropEnabled)) ?? true,
            ExtraFields.Read<int?>(settings, nameof(CooldownSeconds)),
            ExtraFields.Read<int?>(settings, nameof(MinPlayers)),
            ExtraFields.Read<string[]>(settings, nameof(AllowedLocationIds)) ?? []
        );
    }

    public bool IsLocationAllowed(string locationId)
    {
        return AllowedLocationIds.Length == 0
            || Array.Exists(AllowedLocationIds, allowed => string.Equals(allowed, locationId, StringComparison.OrdinalIgnoreCase));
    }
}
