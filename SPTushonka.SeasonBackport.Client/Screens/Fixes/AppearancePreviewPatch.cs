using System.Reflection;
using System.Threading.Tasks;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

public class AppearancePreviewPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(AppearanceSelector), nameof(AppearanceSelector.UpdatePreview));
    }

    [PatchPrefix]
    public static bool PatchPrefix(AppearanceSelector __instance, ref Il2CppSystem.Threading.Tasks.Task __result)
    {
        __result = UpdateAsync(__instance).ToIl2Cpp();
        return false;
    }

    private static async Task UpdateAsync(AppearanceSelector selector)
    {
        var closed = selector.UI.CancellationToken;
        await selector._preview.Show(selector._previewProfile).AsManaged();

        var model = selector._preview.PlayerModelView;
        if (model.LoadingComplete)
        {
            if (selector._materialChanger != null)
            {
                selector._materialChanger.ChangeMaterials(model._playerModelLoader.PlayerBody);
            }

            selector.HideSlots();
        }

        // The screens that wait for the preview stop here
        closed.ThrowIfCancellationRequested();
    }
}
