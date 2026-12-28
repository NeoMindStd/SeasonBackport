using BepInEx.Logging;
using EFT.Hideout;

namespace SPTushonka.SeasonBackport.Screens.Loading;

internal static class ModeVideo
{
    private static ManualLogSource _logger;
    private static GameModeLoadingScreen _screen;

    public static EGameMode Mode { get; set; }

    public static void Init(ManualLogSource logger)
    {
        _logger = logger;
    }

    public static bool TryShow(PveGameModeLoadingScreen screen)
    {
        var path = GameModeLoadingScreen.GetVideoPath(Mode);
        if (path == null)
        {
            return false;
        }

        _screen ??= new GameModeLoadingScreen(screen, _logger);
        _screen.Show(path);
        return true;
    }

    public static bool TryHide()
    {
        if (_screen == null || !_screen.IsShown)
        {
            return false;
        }

        _screen.LoadComplete();
        return true;
    }
}
