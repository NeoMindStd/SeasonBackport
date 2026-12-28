using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine.Video;

namespace SPTushonka.SeasonBackport.Screens.Video;

public class StreamingVideoPathPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(StreamingVideoPlayer), nameof(StreamingVideoPlayer.ApplyStreamingAssetsPath));
    }

    [PatchPrefix]
    public static bool PatchPrefix(StreamingVideoPlayer __instance)
    {
        var player = __instance._videoPlayer;
        var url = VideoFiles.FindUrl(__instance._streamingAssetsPath);
        if (player == null || url == null)
        {
            return true;
        }

        if (player.source != VideoSource.Url || player.url != url)
        {
            player.source = VideoSource.Url;
            player.url = url;
        }

        return false;
    }
}
