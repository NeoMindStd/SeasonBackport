using System.Reflection;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

// Without a picture the game hides the image in the header
public class ProfilePictureHeaderPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ProfileDisplaySelector), nameof(ProfileDisplaySelector.ApplyCurrentIcon));
    }

    [PatchPrefix]
    public static void PatchPrefix(ref ProfileDisplayOption option)
    {
        option = null;
    }
}
