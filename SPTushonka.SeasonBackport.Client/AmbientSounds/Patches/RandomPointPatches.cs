using System.Reflection;
using Audio.AmbientSubsystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.AmbientSounds.Patches;

public class RandomPointEventsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SoundPlayerRandomPointComponent), nameof(SoundPlayerRandomPointComponent.Awake));
    }

    // Without RequiresVirtualSchedule the game never raises VirtualClipStarted, so it serves as the event for finished clips
    [PatchPostfix]
    public static void PatchPostfix(SoundPlayerRandomPointComponent __instance)
    {
        var player = __instance._randomPlayer;
        if (player == null)
        {
            return;
        }

        var move = player.VirtualClipStartedField;
        player.RequiresVirtualSchedule = false;
        player.remove_Played(move);
        player.add_StartPlay(move);
    }
}

public class RandomClipFinishedPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BaseRandomAmbientSoundPlayer), nameof(BaseRandomAmbientSoundPlayer.UpdateRandomSchedule));
    }

    [PatchPrefix]
    public static void PatchPrefix(BaseRandomAmbientSoundPlayer __instance, out bool __state)
    {
        __state = __instance._isPlayingVirtualClip;
    }

    [PatchPostfix]
    public static void PatchPostfix(BaseRandomAmbientSoundPlayer __instance, bool __state)
    {
        if (__state && !__instance._isPlayingVirtualClip)
        {
            __instance.VirtualClipStartedField?.Invoke();
        }
    }
}

public class RandomClipRestoredPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BaseRandomAmbientSoundPlayer), nameof(BaseRandomAmbientSoundPlayer.RestorePlayback));
    }

    [PatchPrefix]
    public static void PatchPrefix(BaseRandomAmbientSoundPlayer __instance, out bool __state)
    {
        __state = __instance._isPlayingVirtualClip;
    }

    [PatchPostfix]
    public static void PatchPostfix(BaseRandomAmbientSoundPlayer __instance, bool __state)
    {
        if (__state && !__instance._isPlayingVirtualClip)
        {
            __instance.VirtualClipStartedField?.Invoke();
        }
    }
}
