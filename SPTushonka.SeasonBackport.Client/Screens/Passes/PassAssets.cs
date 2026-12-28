using BepInEx.Logging;
using SPTushonka.SeasonBackport.Screens.Prefabs;

namespace SPTushonka.SeasonBackport.Screens.Passes;

internal static class PassAssets
{
    public static PrefabBundle List { get; private set; }
    public static PrefabBundle SeasonTwoHub { get; private set; }

    public static void Init(ManualLogSource logger)
    {
        List = new PrefabBundle("screens14_passlist", logger);
        SeasonTwoHub = new PrefabBundle("screens14_season2hub", logger);
    }
}
