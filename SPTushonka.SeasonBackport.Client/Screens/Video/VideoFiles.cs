using System.IO;
using System.Reflection;

namespace SPTushonka.SeasonBackport.Screens.Video;

internal static class VideoFiles
{
    private const string GameFolder = "Video";

    private static readonly string _folder = Path.Combine(Path.GetDirectoryName(Assembly.GetExecutingAssembly().Location), "video");

    public static string FindUrl(string streamingAssetsPath)
    {
        if (string.IsNullOrEmpty(streamingAssetsPath))
        {
            return null;
        }

        var relative = streamingAssetsPath.Replace('\\', '/');
        if (!relative.StartsWith(GameFolder + "/"))
        {
            return null;
        }

        var path = Path.Combine(_folder, relative[(GameFolder.Length + 1)..]);
        if (!File.Exists(path))
        {
            return null;
        }

        // The video player does not open a url with backslashes
        return "file://" + path.Replace('\\', '/');
    }
}
