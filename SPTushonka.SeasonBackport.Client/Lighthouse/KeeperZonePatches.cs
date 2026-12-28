using System.Reflection;
using System.Threading.Tasks;
using Cutscene;
using EFT;
using EFT.Dialogs;
using EFT.GlobalEvents;
using HarmonyLib;
using SPTushonka.Reflection.Il2Cpp;
using SPTushonka.Reflection.Patching;

namespace SPTushonka.SeasonBackport.Lighthouse;

public class DroppedCutscenePatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LighthouseKeeperZone), nameof(LighthouseKeeperZone.DropShowCutscene));
    }

    [PatchPostfix]
    public static void PatchPostfix(LighthouseKeeperZone __instance)
    {
        if (__instance._isMyPlayerInsideZone)
        {
            __instance.LeaveZoneAfterDroppedCutscene();
        }
    }
}

public class ZoneReconnectPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
#pragma warning disable SPT0003 // The body is shared with the listener that only calls this method
        return AccessTools.Method(typeof(LighthouseKeeperZone), nameof(LighthouseKeeperZone.OnMyPlayerInBufferZoneStatusChange));
#pragma warning restore SPT0003
    }

    [PatchPostfix]
    public static void PatchPostfix(LighthouseKeeperZone __instance, MyPlayerInBufferZoneStatusEvent __0)
    {
        if (__0.InsideZone && __0.AfterReconnect && !__instance._isZoneBlocked && __instance._isMyPlayerInsideZone)
        {
            __instance.LeaveZoneAfterDroppedCutscene();
        }
    }
}

public class ZoneExitPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LighthouseKeeperZone), nameof(LighthouseKeeperZone.DialogControllerOnOnActionFinished));
    }

    [PatchPrefix]
    public static bool PatchPrefix(LighthouseKeeperZone __instance, DialogAction __0)
    {
        if (__0.Type != DialogAction.EActionType.QuitAction)
        {
            return true;
        }

        _ = TryExit(__instance);
        return false;
    }

    private static async Task TryExit(LighthouseKeeperZone zone)
    {
        while (InGameCutsceneController.HasInstance && InGameCutsceneController.Instance.IsPlaying())
        {
            await Il2CppSystem.Threading.Tasks.Task.Delay(100).AsManaged();
        }

        if (zone != null && InGameCutsceneController.HasInstance)
        {
            zone._exitZoneTrigger.CallStartCutscene(GamePlayerOwner.MyPlayer);
        }

        zone.StopListeningToDialog();
    }
}

public class ZoneDestroyPatch : ModulePatch
{
    protected override MethodBase GetTargetMethod()
    {
        return AccessTools.Method(typeof(LighthouseKeeperZone), nameof(LighthouseKeeperZone.OnDestroy));
    }

    [PatchPrefix]
    public static bool PatchPrefix(LighthouseKeeperZone __instance)
    {
        // The game would create a new cutscene controller here only to unsubscribe from it
        if (InGameCutsceneController.HasInstance)
        {
            return true;
        }

        GlobalEventsController.Instance.CreateCommonEvent<ToggleShowInGameCursorEvent>().Invoke(false);
        __instance._unsubscribeFromGlobalEvents?.Invoke();
        __instance._unsubscribeFromGlobalEvents = null;
        return false;
    }
}
