using System;
using System.Reflection;
using HarmonyLib;
using JsonType;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Maps;

public class SingleRaidTimePatch : ModulePatch
{
    private const string EndOfLine = "End_of_line";

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LocationLevelVariants), nameof(LocationLevelVariants.IsTimeSelectionAllowed));
    }

    [PatchPostfix]
    public static void PatchPostfix(LocationSettings.Location __0, LocationSettings __1, ref bool __result)
    {
        __result = __result && !string.Equals(__0.GetBaseLocation(__1)?.Id, EndOfLine, StringComparison.OrdinalIgnoreCase);
    }
}
