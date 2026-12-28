using System.Collections.Generic;
using System.Text.Json;

namespace SPTushonka.SeasonBackport.Interactives;

internal static class InteractivesData
{
    public static Dictionary<string, T> Load<T>(string file)
    {
        using var stream = typeof(InteractivesData).Assembly.GetManifestResourceStream($"Interactives.{file}.json");
        return JsonSerializer.Deserialize<Dictionary<string, T>>(stream);
    }
}
