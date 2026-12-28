using System.Reflection;
using EFT.UI;
using EFT.UI.Seasons;
using EFT.UI.SessionEnd;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Screens.Values;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Screens.SceneValues;

public class CommonUIValuesPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(CommonUI), nameof(CommonUI.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(CommonUI __instance)
    {
        UiValues.ApplyToChildren(__instance.transform, "CommonUIScene");
        PrefabValues.Apply(__instance.SpectatorScreen._viewTemplate);

        var tasks = __instance.InventoryScreen.GetComponentInChildren<TasksPanel>(true);
        var description = tasks._notesTaskDescriptionTemplate.GetComponent<NotesTaskDescriptionShort>();
        PrefabValues.Apply(description._rewardListPrefab.transform);
    }
}

public class MenuUIValuesPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MenuUI), nameof(MenuUI.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(MenuUI __instance)
    {
        UiValues.ApplyToChildren(__instance.transform, "MenuUIScene");
        PrefabValues.Apply(__instance.GetComponentInChildren<TacticalClothingView>(true)._clothingItemTemplate);

        foreach (var page in __instance.SeasonsHubScreen.GetComponentsInChildren<BattlePassRewardPageView>(true))
        {
            RewardTileSounds.Add(page._viewTemplate.transform);
        }

        foreach (var page in __instance.GetComponentsInChildren<SeasonRankRewardPageView>(true))
        {
            RewardTileSounds.Add(page._viewTemplate.transform);
        }
    }
}

public class PreloaderUIValuesPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(PreloaderUI), nameof(PreloaderUI.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(PreloaderUI __instance)
    {
        UiValues.ApplyToChildren(__instance.transform, "PreloaderUIScene");
        PrefabValues.Apply(__instance.GetComponentInChildren<BattlePassExchangeWindow>(true)._slotPlaceHolders.transform);
    }
}

public class SessionEndUIValuesPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(SessionEndUI), nameof(SessionEndUI.Awake));
    }

    [PatchPostfix]
    public static void PatchPostfix(SessionEndUI __instance)
    {
        UiValues.ApplyToChildren(__instance.transform, "SessionEndUIScene");
    }
}

internal static class PrefabValues
{
    public static void Apply(Component prefab)
    {
        UiValues.Apply(prefab.transform, "Prefabs");
    }
}
