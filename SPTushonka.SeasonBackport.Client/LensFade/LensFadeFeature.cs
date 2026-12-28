using SPTushonka.SeasonBackport.LensFade.Patches;

namespace SPTushonka.SeasonBackport.LensFade;

public static class LensFadeFeature
{
    public static void Enable()
    {
        new UpdateOpticSightsPatch().Enable();
        new ForceLensFadePatch().Enable();
    }
}
