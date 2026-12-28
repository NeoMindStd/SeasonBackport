namespace CommonAssets.Scripts.Audio;

internal sealed record ChanceCueSettings(
    float Chance,
    float ChanceIncrease,
    float CheckIntervalSeconds,
    float HearDurationSeconds,
    int MinSounds,
    int MaxSounds,
    float Volume
);
