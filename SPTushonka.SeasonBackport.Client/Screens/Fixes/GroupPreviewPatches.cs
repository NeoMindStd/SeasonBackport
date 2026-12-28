using System;
using System.Reflection;
using EFT.UI.Matchmaker;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Fixes;

public class GroupPreviewShowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MatchMakerGroupPreview), nameof(MatchMakerGroupPreview.Show));
    }

    [PatchPostfix]
    public static void PatchPostfix(MatchMakerGroupPreview __instance)
    {
        var maxCount = __instance._matchmakerPlayersController.MaxGroupCount;
        __instance.UI.AddDisposable(maxCount.Subscribe((Action<int>)(_ => __instance.UpdateGroup())));
    }
}

public class GroupPreviewUpdatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MatchMakerGroupPreview), nameof(MatchMakerGroupPreview.UpdateGroup));
    }

    [PatchPrefix]
    public static void PatchPrefix(MatchMakerGroupPreview __instance)
    {
        var controller = __instance._matchmakerPlayersController;
        GroupPlaces.Show(__instance, controller.CanShowGroupPreview ? controller.MaxGroupPlayersCount - 1 : 0);
    }
}

public class GroupPreviewClosePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MatchMakerGroupPreview), nameof(MatchMakerGroupPreview.Close));
    }

    [PatchPostfix]
    public static void PatchPostfix(MatchMakerGroupPreview __instance)
    {
        GroupPlaces.Show(__instance, int.MaxValue);
    }
}

internal static class GroupPlaces
{
    public static void Show(MatchMakerGroupPreview preview, int count)
    {
        var places = preview._comradeViewHolderPositions;
        for (var i = 0; i < places.Count; i++)
        {
            places[i].PlaceHolder.gameObject.SetActive(i < count);
        }
    }
}
