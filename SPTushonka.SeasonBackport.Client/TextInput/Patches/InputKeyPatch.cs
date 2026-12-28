using System.Reflection;
using EFT.InputSystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.TextInput.Patches;

public class InputKeyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(InputKey), nameof(InputKey.Update));
    }

    [PatchPrefix]
    public static bool PatchPrefix(InputKey __instance)
    {
        if (!TextKeys.IsBlocked(__instance.Key))
        {
            return true;
        }

        __instance.Press = TextKeys.Release(__instance.Press);
        return false;
    }
}
