using System.Reflection;
using EFT.PlayerIcons;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.PlayerPictures.Patches;

public class PictureStartPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PlayerIconCreator), nameof(PlayerIconCreator.GetModel));
    }

    [PatchPrefix]
    public static void PatchPrefix(PlayerIconRequest __0)
    {
        PictureQueue.Start(__0);
    }
}

public class PictureEndPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PlayerIconCreator), nameof(PlayerIconCreator.CompleteRender));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        PictureQueue.End();
    }
}

public class PictureErrorPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PlayerIconCreator), nameof(PlayerIconCreator.RenderModel));
    }

    [PatchPostfix]
    public static void PatchPostfix(PlayerIconCreator __instance, PlayerIconRequest __0, Il2CppSystem.Threading.Tasks.Task __result)
    {
        _ = PictureQueue.FreeAfterError(__instance, __0, __result);
    }
}
