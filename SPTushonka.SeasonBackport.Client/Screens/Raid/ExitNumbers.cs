using System.Collections.Generic;
using EFT.Interactive;
using EFT.Interactive.SecretExfiltrations;
using Il2CppInterop.Runtime.InteropTypes.Arrays;

namespace SPTushonka.SeasonBackport.Screens.Raid;

/// <summary>
///     Numbers of the exits in the exit list. Secret exits follow after the others
/// </summary>
internal static class ExitNumbers
{
    private static readonly Dictionary<string, int> Numbers = [];

    public static void Set(Il2CppReferenceArray<ExfiltrationPoint> points, Il2CppReferenceArray<SecretExfiltrationPoint> secretPoints)
    {
        var number = 0;
        foreach (var point in points)
        {
            Numbers.TryAdd(point.Settings.Name, ++number);
        }

        foreach (var point in secretPoints)
        {
            Numbers.TryAdd(point.Settings.Name, ++number);
        }
    }

    public static int Get(ExfiltrationPoint point)
    {
        return Numbers.GetValueOrDefault(point.Settings.Name, -1);
    }

    public static void Clear()
    {
        Numbers.Clear();
    }
}
