using System.Collections.Generic;
using System.Reflection;
using EFT;
using HarmonyLib;
using JsonType;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class RaidDocumentsPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(GameWorld), nameof(GameWorld.ManageBattlePassDocumentLoot));
    }

    [PatchPrefix]
    [HarmonyPriority(Priority.First)]
    public static void PatchPrefix(GameWorld __instance, Player __0, out List<JsonLootItem> __state)
    {
        __state = RaidDocuments.KeepSelected(__instance, __0);
    }

    [PatchFinalizer]
    public static void PatchFinalizer(GameWorld __instance, List<JsonLootItem> __state)
    {
        RaidDocuments.Restore(__instance, __state);
    }
}
