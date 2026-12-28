namespace SPTushonka.SeasonBackport.Screens.SceneValues;

public static class SceneValuesFeature
{
    public static void Enable()
    {
        new CommonUIValuesPatch().Enable();
        new MenuUIValuesPatch().Enable();
        new PreloaderUIValuesPatch().Enable();
        new SessionEndUIValuesPatch().Enable();
        new SplashPicturesPatch().Enable();
        new CustomizationScrollPatch().Enable();
        new LeagueTutorialKeysPatch().Enable();
        new DroneLayerPatch().Enable();
        new HideoutCameraPatch().Enable();
        new SoundVolumePatch().Enable();
    }
}
