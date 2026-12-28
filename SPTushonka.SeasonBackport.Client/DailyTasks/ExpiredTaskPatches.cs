using System;
using System.Collections.Generic;
using System.Reflection;
using EFT;
using EFT.Quests;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.DailyTasks;

public class DailyTaskCreatePatch : ModulePatch
{
    private static readonly HashSet<IntPtr> ExpiredTasks = [];

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.FirstConstructor(typeof(DailyQuest), constructor => constructor.GetParameters().Length == 5);
    }

    [PatchPostfix]
    public static void PatchPostfix(DailyQuest __instance)
    {
        if (__instance.ExpirationDate <= DateTimeExtensions.UtcNowUnixInt)
        {
            ExpiredTasks.Add(__instance.Pointer);
        }
        else
        {
            ExpiredTasks.Remove(__instance.Pointer);
        }
    }

    internal static bool RemoveExpired(Quest task)
    {
        return ExpiredTasks.Remove(task.Pointer);
    }
}

public class ExpiredTaskStatusPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(Quest), nameof(Quest.SetStatus));
    }

    [PatchPrefix]
    public static void PatchPrefix(Quest __instance, EQuestStatus __0, ref bool __1)
    {
        if (__0 == EQuestStatus.Expired && DailyTaskCreatePatch.RemoveExpired(__instance))
        {
            __1 = false;
        }
    }
}
