using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.SceneValues;

public class SoundVolumePatch : ModulePatch
{
    private const float FullVolume = 1f;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GUISounds), nameof(GUISounds.PlayUISound));
    }

    [PatchPrefix]
    public static bool PatchPrefix(GUISounds __instance, EUISoundType __0)
    {
        var volume = GetVolume(__0);
        if (volume == FullVolume || !__instance._UISounds._UIClipsIndex.TryGetValue(__0, out var clip))
        {
            return true;
        }

        __instance.PlaySound(clip, false, false, volume);
        return false;
    }

    private static float GetVolume(EUISoundType sound)
    {
        return sound switch
        {
            EUISoundType.SeasonBPRankButtonClick => 0.9f,
            EUISoundType.SeasonSmallRewardChooseButtonClick or EUISoundType.SeasonPageTurnButtonClick => 0.8f,
            _ => FullVolume,
        };
    }
}
