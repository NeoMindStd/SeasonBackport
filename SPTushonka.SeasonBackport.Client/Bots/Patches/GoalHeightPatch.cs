using System.Reflection;
using EFT;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using UnityEngine;

namespace SPTushonka.SeasonBackport.Bots.Patches;

public class GoalHeightPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BotCalcGoal), nameof(BotCalcGoal.FindMinIndex));
    }

    [PatchPrefix]
    public static bool PatchPrefix(
        BotCalcGoal __instance,
        BotOwner bot,
        Il2CppSystem.Func<PlaceForCheck, bool> condiction,
        ref int minIndex,
        ref double minPoint
    )
    {
        if (!GoalHeights.TryGet(bot, out var maxHeight))
        {
            return true;
        }

        minIndex = -1;
        minPoint = double.MaxValue;
        var mind = bot.Settings.FileSettings.Mind;
        var places = __instance._owner.BotsGroup.PlacesForCheck;
        var from = bot.Position;
        for (var i = 0; i < places.Count; i++)
        {
            var place = places[i];
            var way = from - place.Position;
            if (Mathf.Abs(way.y) > maxHeight || !condiction.Invoke(place))
            {
                continue;
            }

            var coefficient = place.IsDanger ? mind.SIMPLE_POINT_CHOOSE_COEF : mind.DANGER_POINT_CHOOSE_COEF;
            var points = __instance.CalculateCoef(bot, Time.time - place.CreatedTime, way.magnitude, coefficient);
            if (points < minPoint)
            {
                minIndex = i;
                minPoint = points;
            }
        }

        return false;
    }
}
