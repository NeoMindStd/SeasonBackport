using System;
using System.Collections.Generic;
using System.IO;
using System.Reflection;

namespace SPTushonka.SeasonBackport.Maps;

internal static class ModFiles
{
    private const string GameFolder = "StreamingAssets/";

    private static readonly Dictionary<string, string> Files = new(StringComparer.OrdinalIgnoreCase);

    public static void Index()
    {
        var root = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "files");
        if (!Directory.Exists(root))
        {
            return;
        }

        foreach (var file in Directory.EnumerateFiles(root, "*", SearchOption.AllDirectories))
        {
            Files[Path.GetRelativePath(root, file).Replace('\\', '/')] = file;
        }
    }

    public static void Redirect(ref string path)
    {
        if (path is null)
        {
            return;
        }

        var normalized = path.Replace('\\', '/');
        var start = normalized.LastIndexOf(GameFolder, StringComparison.OrdinalIgnoreCase);
        if (start >= 0 && Files.TryGetValue(normalized[(start + GameFolder.Length)..], out var file))
        {
            path = file;
        }
    }
}
