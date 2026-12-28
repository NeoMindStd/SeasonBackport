using EFT;
using EFT.GlobalEvents;

namespace SPTushonka.SeasonBackport.Lighthouse;

internal static class KeeperZoneExtensions
{
    extension(LighthouseKeeperZone zone)
    {
        /// <summary>
        ///     Close the dialogue and give the camera back to the player
        /// </summary>
        public void LeaveZoneAfterDroppedCutscene()
        {
            var dialog = zone._dialogUI;
            if (dialog != null)
            {
                zone.StopListeningToDialog();
                if (!dialog.Closed)
                {
                    dialog.CloseScreen();
                }
            }

            zone._playerCameraCamFovChanger.ReturnFov(1f);
            zone._lookAt.ToggleWorking(false);

            var player = GamePlayerOwner.MyPlayer;
            if (player != null)
            {
                zone.OnExitedZone(player);
                return;
            }

            zone._state = InteractWithKeeperZoneEvent.EInteractState.Exited;
            zone._isMyPlayerInsideZone = false;
        }

        public void StopListeningToDialog()
        {
            var dialog = zone._dialogUI.DialogController;
            var handlers = dialog.OnActionFinishedField?.GetInvocationList();
            if (handlers == null)
            {
                return;
            }

            foreach (var handler in handlers)
            {
                if (handler.m_target?.Pointer == zone.Pointer)
                {
                    dialog.remove_OnActionFinished(handler.Cast<Il2CppSystem.Action<EFT.Dialogs.DialogAction>>());
                }
            }
        }
    }
}
