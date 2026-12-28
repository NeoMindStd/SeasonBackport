internal sealed record PovadyrStageOverride(
    string EventId,
    int? MaxPhantoms,
    int? MaxFollowers,
    int? SpawnRequestCount,
    int? MaxFollowerRespawns,
    bool? BossDoFight
)
{
    private const int MAX_COUNT = 50;

    public bool HasAnyValue
    {
        get
        {
            return BossDoFight.HasValue
                || MaxPhantoms.HasValue
                || MaxFollowers.HasValue
                || SpawnRequestCount.HasValue
                || MaxFollowerRespawns.HasValue;
        }
    }

    public bool TryValidate()
    {
        return !string.IsNullOrWhiteSpace(EventId)
            && HasAnyValue
            && IsInRange(MaxPhantoms, 0)
            && IsInRange(MaxFollowers, 0)
            && IsInRange(SpawnRequestCount, 1)
            && IsInRange(MaxFollowerRespawns, -1);
    }

    public void ApplyTo(PovadyrStage stage)
    {
        stage.BossDoFight = BossDoFight ?? stage.BossDoFight;
        stage.MaxPhantoms = MaxPhantoms ?? stage.MaxPhantoms;
        stage.MaxFollowers = MaxFollowers ?? stage.MaxFollowers;
        stage.SpawnRequestCount = SpawnRequestCount ?? stage.SpawnRequestCount;
        stage.MaxFollowerRespawns = MaxFollowerRespawns ?? stage.MaxFollowerRespawns;
    }

    private static bool IsInRange(int? value, int minimum)
    {
        return !value.HasValue || (value >= minimum && value <= MAX_COUNT);
    }
}
