using System.Reflection;
using EFT;
using EFT.UI;
using HarmonyLib;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.MainMenu;

public class ReadyScreenLockPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(MainMenuShowOperation), nameof(MainMenuShowOperation.ShowScreen));
    }

    [PatchPrefix]
    public static bool PatchPrefix(MainMenuShowOperation __instance, EMenuType __0)
    {
        return __0 is not (EMenuType.Player or EMenuType.PlayerQuestsScreen)
            || !__instance.Matchmaker.MatchmakerPlayersController.IsProcessingReadyButtonPress.Value;
    }
}
