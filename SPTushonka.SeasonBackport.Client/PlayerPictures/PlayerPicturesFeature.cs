using SPTushonka.SeasonBackport.PlayerPictures.Patches;

namespace SPTushonka.SeasonBackport.PlayerPictures;

public static class PlayerPicturesFeature
{
    public static void Enable()
    {
        new PictureStartPatch().Enable();
        new PictureEndPatch().Enable();
        new PictureErrorPatch().Enable();
    }
}
