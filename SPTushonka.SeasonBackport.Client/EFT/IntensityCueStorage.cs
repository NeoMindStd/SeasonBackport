using UnityEngine;

namespace EFT;

internal sealed record IntensityCueStorage(IntensityCueCategory[] Categories)
{
    public IntensityCueEntry Pick(int intensity, IntensityCueEntry previous)
    {
        var total = 0f;
        foreach (var category in Categories)
        {
            total += IsUnlocked(category, intensity) ? category.Weight : 0f;
        }

        var rest = Random.value * total;
        IntensityCueCategory picked = null;
        foreach (var category in Categories)
        {
            if (!IsUnlocked(category, intensity))
            {
                continue;
            }

            picked = category;
            rest -= category.Weight;
            if (rest <= 0f)
            {
                break;
            }
        }

        return picked == null ? null : PickEntry(picked.Entries, previous);
    }

    private static bool IsUnlocked(IntensityCueCategory category, int intensity)
    {
        return category.Weight > 0f && category.MinIntensity <= intensity;
    }

    private static IntensityCueEntry PickEntry(IntensityCueEntry[] entries, IntensityCueEntry previous)
    {
        var entry = entries[Random.Range(0, entries.Length)];
        while (entry == previous && entries.Length > 1)
        {
            entry = entries[Random.Range(0, entries.Length)];
        }

        return entry;
    }
}
