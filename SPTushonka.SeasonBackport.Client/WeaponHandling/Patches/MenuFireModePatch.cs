using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.ItemModes;

namespace SPTushonka.SeasonBackport.WeaponHandling.Patches;

public class MenuFireModePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player.FirearmController.Idling), nameof(Player.FirearmController.Idling.ChangeFireMode));
    }

    [PatchPrefix]
    public static void PatchPrefix(Player.FirearmController.Idling __instance, out float __state)
    {
        __state = 0f;
        if (ItemModeSwitcher.SkipsHandAnimation(__instance.FirearmsAnimator))
        {
            __state = __instance.Player.BodyAnimatorCommon.GetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH);
        }
    }

    [PatchPostfix]
    public static void PatchPostfix(Player.FirearmController.Idling __instance, float __state)
    {
        if (ItemModeSwitcher.SkipsHandAnimation(__instance.FirearmsAnimator))
        {
            __instance.Player.BodyAnimatorCommon.SetFloat(PlayerAnimator.RELOAD_FLOAT_PARAM_HASH, __state);
        }
    }
}
