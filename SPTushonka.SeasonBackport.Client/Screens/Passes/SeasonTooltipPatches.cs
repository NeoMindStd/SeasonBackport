using System.Reflection;
using EFT;
using EFT.UI.Seasons;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class DocumentsTooltipPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassInventoryItemsView), nameof(BattlePassInventoryItemsView.Show));
    }

    [PatchPostfix]
    public static void PatchPostfix(BattlePassInventoryItemsView __instance)
    {
        __instance._tooltip = SeasonTooltip.Get();
    }
}

public class DocumentLimitsTextPatch : ModulePatch
{
    private const string Limits = "UI/BattlePass/DocsTooltip{0}{1}{2}{3}{4}{5}";
    private const string TimeLeft = "UI/BattlePass/DocsLimitTimer{0}";
    private const string NotStarted = "UI/Battlepass/DocsLimitTimerNotStarted";

    private static readonly EGameMode[] _modes = [EGameMode.Regular, EGameMode.Pve, EGameMode.PvpSeason];

    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassInventoryItemsView), nameof(BattlePassInventoryItemsView.GetTooltipText));
    }

    [PatchPrefix]
    public static bool PatchPrefix(BattlePassInventoryItemsView __instance, long timeLeftSeconds, ref string __result)
    {
        var values = new object[_modes.Length * 2];
        for (var i = 0; i < _modes.Length; i++)
        {
            values[i * 2] = _modes[i].Localized();
            values[i * 2 + 1] = __instance._battlePass.DocumentLimits.GetLimit(_modes[i]);
        }

        var timer = timeLeftSeconds > 0 ? string.Format(TimeLeft.Localized(), GetTimeText(timeLeftSeconds)) : NotStarted.Localized();
        __result = $"{string.Format(Limits.Localized(), values)}\n{timer}";
        return false;
    }

    private static string GetTimeText(long seconds)
    {
        return Il2CppSystem.TimeSpan.FromSeconds(seconds).DailyQuestFormat();
    }
}

public class DocumentItemTooltipPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassBaseItemView), nameof(BattlePassBaseItemView.ShowInternal));
    }

    [PatchPostfix]
    public static void PatchPostfix(BattlePassBaseItemView __instance)
    {
        __instance._tooltip = SeasonTooltip.Get();
    }
}
