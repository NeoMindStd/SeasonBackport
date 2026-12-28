using System;
using System.Reflection;
using EFT.AssetsManager;
using HarmonyLib;
using SPTushonka.Custom.Utils;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Maps;

public class MapBundlePathPatch : ModulePatch
{
    private const string BundleFolder = "/Windows/";

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BundlesManager.BundleLoadOperation), nameof(BundlesManager.BundleLoadOperation.TryGetLocalPath));
    }

    [PatchPostfix]
    private static void PatchPostfix(string __0, ref string __1, ref bool __result)
    {
        var start = __0.LastIndexOf(BundleFolder, StringComparison.OrdinalIgnoreCase);
        if (start < 0 || !BundleManager.Bundles.TryGetValue(__0[(start + BundleFolder.Length)..], out var bundle))
        {
            return;
        }

        __1 = BundleManager.GetBundleFilePath(bundle);
        __result = true;
    }
}
