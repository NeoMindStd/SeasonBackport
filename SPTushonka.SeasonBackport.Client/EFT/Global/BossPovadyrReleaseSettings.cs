using System;
using System.Text.Json;

internal sealed record BossPovadyrReleaseSettings
{
    private const int MaxHeals = 32;
    private const float MaxTeleportDistance = 300f;
    private const float MaxApproachDistance = 200f;
    private const float MinReleaseInterval = 0.1f;

    public float BossApproachChance { get; init; }
    public float BossApproachMaxEnemyDist { get; init; }
    public float BossApproachMinEnemyDist { get; init; }
    public float BossApproachUnseenMinSec { get; init; }
    public float HiddenMinSec { get; init; }
    public float KeepDistEnemyDist { get; init; }
    public float KeepDistSeenSec { get; init; }
    public int MaxHealsAfterOtherTeleport { get; init; }
    public float PeekHideFurtherChance { get; init; }
    public float PhantomLifetimeSec { get; init; }
    public float ReleaseIntervalSec { get; init; }
    public float RetreatSeenCheckDelaySec { get; init; }
    public float RetreatTeleportMinSec { get; init; }
    public float TeleportMinEnemyDist { get; init; }
    public float TeleportMaxEnemyDist { get; init; }

    // The game keeps this list as a text with JSON inside
    public string StageOverrides { get; init; }

    public PovadyrStageOverride[] ParseStageOverrides()
    {
        if (string.IsNullOrEmpty(StageOverrides))
        {
            return [];
        }

        try
        {
            return Array.FindAll(JsonSerializer.Deserialize<PovadyrStageOverride[]>(StageOverrides), change => change.TryValidate());
        }
        catch (JsonException)
        {
            return [];
        }
    }

    public BossPovadyrReleaseSettings Clamp()
    {
        var minTeleport = Math.Clamp(TeleportMinEnemyDist, 0f, MaxTeleportDistance);
        var minApproach = Math.Clamp(BossApproachMinEnemyDist, 0f, MaxApproachDistance);
        return this with
        {
            BossApproachChance = Math.Clamp(BossApproachChance, 0f, 1f),
            BossApproachMinEnemyDist = minApproach,
            BossApproachMaxEnemyDist = Math.Clamp(BossApproachMaxEnemyDist, minApproach, MaxApproachDistance),
            BossApproachUnseenMinSec = Math.Max(0f, BossApproachUnseenMinSec),
            HiddenMinSec = Math.Max(0f, HiddenMinSec),
            KeepDistEnemyDist = Math.Max(0f, KeepDistEnemyDist),
            KeepDistSeenSec = Math.Max(0f, KeepDistSeenSec),
            MaxHealsAfterOtherTeleport = Math.Clamp(MaxHealsAfterOtherTeleport, 0, MaxHeals),
            PeekHideFurtherChance = Math.Clamp(PeekHideFurtherChance, 0f, 1f),
            PhantomLifetimeSec = Math.Max(0f, PhantomLifetimeSec),
            ReleaseIntervalSec = Math.Max(MinReleaseInterval, ReleaseIntervalSec),
            RetreatSeenCheckDelaySec = Math.Max(0f, RetreatSeenCheckDelaySec),
            RetreatTeleportMinSec = Math.Max(0f, RetreatTeleportMinSec),
            TeleportMinEnemyDist = minTeleport,
            TeleportMaxEnemyDist = Math.Clamp(TeleportMaxEnemyDist, minTeleport, MaxTeleportDistance),
        };
    }
}
