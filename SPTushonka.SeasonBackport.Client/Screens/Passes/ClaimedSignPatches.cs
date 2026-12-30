using System.Reflection;
using EFT.SeasonBP;
using EFT.UI.Seasons;
using HarmonyLib;
using SPTushonka.Reflection.Patching;
using ShowClosure = EFT.UI.Seasons.BattlePassRewardRequirementsView.__c__DisplayClass5_0;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public class RewardRequirementsShowPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassRewardRequirementsView), nameof(BattlePassRewardRequirementsView.Show));
    }

    [PatchPrefix]
    public static void PatchPrefix(BattlePassReward reward)
    {
        ClaimedSign.Begin(reward);
    }

    [PatchFinalizer]
    public static void PatchFinalizer()
    {
        ClaimedSign.End();
    }
}

public class RewardClaimedStatePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(ShowClosure), nameof(ShowClosure.Method_Internal_Void_0));
    }

    [PatchPostfix]
    public static void PatchPostfix(ShowClosure __instance)
    {
        ClaimedSign.Update(__instance.__4__this, __instance.reward);
    }
}

public class RewardWindowFadeInPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassRewardReceivedPanel), nameof(BattlePassRewardReceivedPanel.FadeIn));
    }

    // The window stops all of its fades at the start of this method
    [PatchPostfix]
    public static void PatchPostfix(BattlePassRewardReceivedPanel __instance)
    {
        ClaimedSign.ShowInWindow(__instance);
    }
}

public class RewardWindowStopPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassRewardReceivedPanel), nameof(BattlePassRewardReceivedPanel.StopTweens));
    }

    [PatchPostfix]
    public static void PatchPostfix()
    {
        ClaimedSign.StopInWindow();
    }
}
