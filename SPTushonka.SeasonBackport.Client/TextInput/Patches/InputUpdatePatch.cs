using System.Reflection;
using EFT.InputSystem;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.TextInput.Patches;

public class InputUpdatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(InputManager), nameof(InputManager.Update));
    }

    [PatchPrefix]
    public static void PatchPrefix()
    {
        TextKeys.Update();
    }
}
