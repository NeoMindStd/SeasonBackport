namespace SPTushonka.SeasonBackport.Povodyr;

internal sealed record SceneStage(
    string EventId,
    bool BossDoFight,
    int MaxPhantoms,
    int MaxFollowers,
    int SpawnRequestCount,
    int MaxFollowerRespawns,
    float[] Center,
    float[] Size,
    int ConnectionGroup,
    string[] Triggers,
    float[][] TeleportPoints,
    int[] TeleportPointGroups
);
