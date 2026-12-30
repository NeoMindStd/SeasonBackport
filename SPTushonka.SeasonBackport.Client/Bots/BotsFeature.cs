using BepInEx.Logging;
using SPTushonka.SeasonBackport.Bots.Patches;

namespace SPTushonka.SeasonBackport.Bots;

internal static class BotsFeature
{
    public static ManualLogSource Log { get; private set; }

    public static void Enable(ManualLogSource log)
    {
        Log = log;
        BotServerFields.Watch();

        new BotCreatePatch().Enable();
        new ChangedCoverPatch().Enable();
        new ApproachPatch().Enable();
        new GroupChangePatch().Enable();

        new LightUpdatePatch().Enable();
        new LightSearchPatch().Enable();
        new LightOffPatch().Enable();
        new DarkPlaceExitPatch().Enable();
        new GoalHeightPatch().Enable();

        new BossSpawnPatch().Enable();
        new BossEscortPatch().Enable();
        new FollowerJoinPatch().Enable();
        new FollowerCatchUpPatch().Enable();

        new AutomaticFirePatch().Enable();
        new AutomaticFireBlockPatch().Enable();
        new FlatThrowPatch().Enable();
        new ThrowAnglePatch().Enable();

        new NeutralRolesPatch().Enable();
        new BackendHostilityPatch().Enable();
        new BtrGunnerHostilityPatch().Enable();
        new ZryachiyEnemyPatch().Enable();
        new ZryachiyCloseCheckPatch().Enable();
        new ZryachiyGesturePatch().Enable();
        new ZryachiyBotHostilityPatch().Enable();
        new ZryachiyPlayerHostilityPatch().Enable();

        new BotCoversPatch().Enable();
        new BotsUpdatePatch().Enable();

        new WedgeLayerPatch().Enable();
        new WedgeBossFoundPatch().Enable();
        new WedgeFlankPatch().Enable();
        new WedgeHelpPatch().Enable();
        new WedgeSectorPatch().Enable();
        new BossCheckPatch().Enable();
        new BotActivationPatch().Enable();
        new BotDeathPatch().Enable();
        new PlayerWarningPatch().Enable();
        new KillerReportPatch().Enable();

        new DoorLinkPatch().Enable();
        new DoorCarvePatch().Enable();
        new DoorUpdatePatch().Enable();
        new DoorStatusPatch().Enable();
        new DoorSearchPatch().Enable();
        new DoorInteractPatch().Enable();
        new DoorBotRemovePatch().Enable();
        new RetreatDoorPatch().Enable();
        new DogFightPatch().Enable();

        new BotsRaidEndPatch().Enable();
    }
}
