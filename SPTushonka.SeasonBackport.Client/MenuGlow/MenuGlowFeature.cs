namespace SPTushonka.SeasonBackport.MenuGlow;

public static class MenuGlowFeature
{
    public static void Enable()
    {
        new MenuGlowInitPatch().Enable();
        new GameModeVisualPatch().Enable();
        new MenuGlowDestroyPatch().Enable();
    }
}
