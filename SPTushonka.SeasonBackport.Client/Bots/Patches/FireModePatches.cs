using System.Reflection;
using EFT.InventoryLogic;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Bots.Patches;

public class AutomaticFirePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotWeaponManager), nameof(BotWeaponManager.CheckOnAutomaticFire));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BotWeaponManager __instance, Weapon weapon)
    {
        if (weapon != null)
        {
            __instance.ChooseFireMode(weapon);
        }

        return false;
    }
}

public class AutomaticFireBlockPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotWeaponManager), nameof(BotWeaponManager.ChecnBlockAuto));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BotWeaponManager __instance, Vector3 from)
    {
        __instance.BlockAutomaticFireFrom(from);
        return false;
    }
}
