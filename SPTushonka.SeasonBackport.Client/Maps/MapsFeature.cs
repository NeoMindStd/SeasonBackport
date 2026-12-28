namespace SPTushonka.SeasonBackport.Maps;

internal static class MapsFeature
{
    public static void Enable()
    {
        ModFiles.Index();

        new MapBundlePathPatch().Enable();
        new CullingFilePathPatch().Enable();
        new AcousticGeometryPathPatch().Enable();
        new AcousticMapPathPatch().Enable();
        new AudioBakePathPatch().Enable();
        new SingleRaidTimePatch().Enable();
    }
}
