using System.Reflection;
using EFT;
using EFT.UI;
using EFT.UI.Settings;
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

public class BackgroundTypePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CustomizationSolver), nameof(CustomizationSolver.SetAvailableCustomizations));
    }

    [PatchPrefix]
    public static void PatchPrefix(CustomizationSolver __instance)
    {
        MenuBackgrounds.SetTypes(__instance);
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

public class BackgroundNamePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GameSettingsTab), nameof(GameSettingsTab.Method_Internal_Static_String_EEnvironmentUIType_PDM_0));
    }

    [PatchPrefix]
    public static bool PatchPrefix(EEnvironmentUIType __0, ref string __result)
    {
        var background = MenuBackgrounds.Find(__0);
        if (background == null)
        {
            return true;
        }

        __result = background.NameKey.Localized();
        return false;
    }
}
