namespace EFT;

internal sealed record IntensityCueCategory(string Name, int MinIntensity, float Weight, IntensityCueEntry[] Entries);
