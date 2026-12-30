using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

// The character window draws this picture itself
public class ProfilePictureHeaderPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ProfileDisplaySelector), nameof(ProfileDisplaySelector.ApplyCurrentIcon));
    }

    [PatchPrefix]
    public static bool PatchPrefix()
    {
        return false;
    }
}
