using System.Reflection;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Bots.Patches;

// The game throws at 45 degrees for an angle type that it does not know
public class FlatThrowPatch : ModulePatch
{
    private const int FlatAngleType = 7;

    public static bool IsFlatThrow { get; private set; }

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(BotGrenadeController),
            nameof(BotGrenadeController.CanThrowGrenade),
            [typeof(Vector3), typeof(Vector3)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(BotGrenadeController __instance)
    {
        IsFlatThrow = __instance._owner.Settings.FileSettings.Grenade.ANG_TYPE == FlatAngleType;
    }

    [PatchFinalizer]
    public static void PatchFinalizer()
    {
        IsFlatThrow = false;
    }
}

public class ThrowAnglePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(
            typeof(AIGrenadeHelper),
            nameof(AIGrenadeHelper.CanThrowGrenade2),
            [typeof(Vector3), typeof(Vector3), typeof(float), typeof(AIGreandeAng), typeof(float), typeof(float)]
        );
    }

    [PatchPrefix]
    public static void PatchPrefix(ref AIGreandeAng greandeAng)
    {
        if (FlatThrowPatch.IsFlatThrow)
        {
            greandeAng = AIGreandeAng.ang5;
        }
    }
}
