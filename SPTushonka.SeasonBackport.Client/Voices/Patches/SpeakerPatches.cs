using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Voices.Patches;

public class SpeakerInitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BaseSpeaker), nameof(BaseSpeaker.Init));
    }

    [PatchPostfix]
    public static void PatchPostfix(BaseSpeaker __instance, string playerVoice)
    {
        VoiceChanges.Apply(__instance, playerVoice);
    }
}

public class SpeakerReplaceVoicePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BaseSpeaker), nameof(BaseSpeaker.ReplaceVoice));
    }

    [PatchPostfix]
    public static void PatchPostfix(BaseSpeaker __instance, string playerVoice)
    {
        VoiceChanges.Apply(__instance, playerVoice);
    }
}
