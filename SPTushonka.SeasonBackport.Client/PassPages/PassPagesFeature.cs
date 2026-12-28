namespace SPTushonka.SeasonBackport.PassPages;

public static class PassPagesFeature
{
    public static void Enable()
    {
        PassShop.Init();
        new PassShopPanelPatch().Enable();
        new PassShopPagePatch().Enable();
        new SeasonIntroPatch().Enable();
    }
}
