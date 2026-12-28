using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.WeaponHandling.Patches;

public class ToggleBipodPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Player.FirearmController), nameof(Player.FirearmController.ToggleBipod));
    }

    [PatchPrefix]
    public static bool PatchPrefix(Player.FirearmController __instance)
    {
        return __instance._player.MovementContext.CurrentState.Name is not (EPlayerState.BlindFire or EPlayerState.Sidestep);
    }
}
