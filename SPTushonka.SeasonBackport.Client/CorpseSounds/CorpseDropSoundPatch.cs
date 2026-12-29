using System.Reflection;
using Comfort.Common;
using Diz.Resources;
using EFT;
using EFT.Interactive;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.CorpseSounds;

public class CorpseDropSoundPatch : ModulePatch
{
    private const string SoundsPath = "assets/content/audio/prefabs/movement/sounds.bundle";
    private const float CheckDelay = 0.5f;

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Corpse), nameof(Corpse.PlayCorpseDropSound));
    }

    [PatchPrefix]
    public static bool PatchPrefix(Corpse __instance)
    {
        if (!__instance.CheckSurfaceRayCast(__instance._pelvis.position, CheckDelay))
        {
            __instance._currentSurface = BaseBallistic.ESurfaceSound.Concrete;
        }

        var sounds = Singleton<IEasyAssets>.Instance.GetAsset<Sounds>(SoundsPath);
        if (sounds != null)
        {
            var surface = sounds.GetSurfaceSet(__instance._currentSurface) ?? sounds.GetSurfaceSet(BaseBallistic.ESurfaceSound.Concrete);
            Singleton<BetterAudio>.Instance.PlayDropItem(surface.ProneDropSoundBank, __instance.transform.position);
        }

        return false;
    }
}
