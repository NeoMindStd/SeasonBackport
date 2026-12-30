using EFT.SeasonBP;
using SPTushonka.Reflection.Utils;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class SeasonPasses
{
    private static BattlePassController _controller;

    public static BattlePassStorage Storage { get; private set; }

    public static void Load()
    {
        var session = PatchConstants.BackEndSession;
        var profile = session?.Profile;
        if (profile?.BattlePass == null || _controller != null && _controller.Pointer == profile.BattlePass.Pointer)
        {
            return;
        }

        _controller = profile.BattlePass;
        Storage = new BattlePassStorage(new PassSession(profile, session.ProfileOfPet));
        Storage.Init();
        if (Storage.SelectedId != null)
        {
            PassSession.SendSelected(Storage.SelectedId);
        }
    }

    // The profile holds only the selected pass once it is loaded
    public static BattlePass FindSelected()
    {
        return _controller?.GetFirst();
    }
}
