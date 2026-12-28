namespace SPTushonka.SeasonBackport.MainMenu;

public static class MainMenuFeature
{
    public static void Enable()
    {
        new ReadyScreenLockPatch().Enable();
    }
}
