namespace SPTushonka.SeasonBackport.PictureCache;

public static class PictureCacheFeature
{
    public static void Enable()
    {
        new CachedPicturePatch().Enable();
    }
}
