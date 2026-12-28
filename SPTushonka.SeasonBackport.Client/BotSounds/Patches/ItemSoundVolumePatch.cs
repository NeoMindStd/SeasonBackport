using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Povodyr;

namespace SPTushonka.SeasonBackport.BotSounds.Patches;

public class ItemSoundVolumePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
#pragma warning disable SPT0002 // The aiming sound keeps its volume
        return AccessTools.Method(typeof(BaseSoundPlayer), nameof(BaseSoundPlayer.PlayClip));
#pragma warning restore SPT0002
    }

    // These roles have the skill BotSoundItemOperationsVolume, always at the level of their BotSound skill
    [PatchPrefix]
    public static void PatchPrefix(BaseSoundPlayer __instance, ref float __2)
    {
        var player = __instance.playersBridge.TryCast<BaseSoundPlayer.PlayerBridge>()?._player;
        if (player != null && PovodyrRoles.Contains(player.Profile.Info.Settings.Role))
        {
            __2 *= player.BotSoundCoefficient;
        }
    }
}
