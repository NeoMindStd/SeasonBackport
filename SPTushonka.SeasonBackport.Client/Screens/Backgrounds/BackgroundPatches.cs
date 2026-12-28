using System.Reflection;
using EFT;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;
using Task = Il2CppSystem.Threading.Tasks.Task;

namespace SPTushonka.SeasonBackport.Screens.Backgrounds;

public class SetEnvironmentPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(EnvironmentUI), nameof(EnvironmentUI.SetEnvironmentAsync));
    }

    [PatchPrefix]
    public static bool PatchPrefix(EnvironmentUI __instance, ref EEnvironmentUIType environmentUiType, ref Task __result)
    {
        if (!MenuBackgrounds.Scenes.Exists)
        {
            return true;
        }

        if (environmentUiType == EEnvironmentUIType.RandomEnvironmentUiType)
        {
            environmentUiType = __instance.GetRandomEnvironment();
        }

        var background = MenuBackgrounds.Find(environmentUiType);
        if (background == null)
        {
            return true;
        }

        __result = BackgroundSwitcher.Switch(__instance, background).ToIl2Cpp();
        return false;
    }
}

public class BackgroundAudioPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MenuEnvironmentAudioController), nameof(MenuEnvironmentAudioController.Initialize));
    }

    [PatchPrefix]
    public static void PatchPrefix(MenuEnvironmentAudioCatalog catalog)
    {
        MenuBackgrounds.AddAudio(catalog);
    }
}

/// <summary>
///     Keeps the saved background of The Unheard Edition owners, the game replaces it once on every new computer
/// </summary>
public class UnheardBackgroundPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
#pragma warning disable SPT0002 // The quest list asks for a different key
        return AccessTools.Method(typeof(PrefsUtils), nameof(PrefsUtils.GetBoolForProfile));
#pragma warning restore SPT0002
    }

    [PatchPrefix]
    public static bool PatchPrefix(string variable, ref bool __result)
    {
        if (variable != "tue_login_first_time")
        {
            return true;
        }

        __result = true;
        return false;
    }
}
