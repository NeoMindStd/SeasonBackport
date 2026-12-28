using System.Reflection;
using Comfort.Common;
using EFT;
using EFT.SeasonBP;
using EFT.UI;
using EFT.UI.Seasons;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.PassPages;

public class PassShopPanelPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BattlePassPanel), nameof(BattlePassPanel.Show));
    }

    [PatchPrefix]
    public static void PatchPrefix(BattlePass __0)
    {
        PassShop.PassId = __0.Id.ToString();
    }
}

public class PassShopPagePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(BrowserUtils), nameof(BrowserUtils.OpenExpansionsPageAsync));
    }

    [PatchPrefix]
    public static void PatchPrefix(ref string __0)
    {
        var settings = Singleton<GlobalConfiguration>.Instance.ExtensionsSettings;
        if (__0 == settings.BattlePassUrl)
        {
            __0 = PassShop.GetBattlePassUrl(settings);
        }
    }
}
