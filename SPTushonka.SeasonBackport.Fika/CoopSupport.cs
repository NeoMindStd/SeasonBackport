using BepInEx.Logging;
using BepInEx.Unity.IL2CPP;
using Fika.Core.Main.Players;
using Fika.Core.Modding;
using Fika.Core.Modding.Events;
using SPTushonka.Reflection.Patching;
using SPTushonka.SeasonBackport.Fika.Ammo;
using SPTushonka.SeasonBackport.Fika.Bots;
using SPTushonka.SeasonBackport.Fika.Corpses;
using SPTushonka.SeasonBackport.Fika.Documents;
using SPTushonka.SeasonBackport.Fika.HitReactions;
using SPTushonka.SeasonBackport.Fika.Magazines;

namespace SPTushonka.SeasonBackport.Fika;

internal static class CoopSupport
{
    internal static ManualLogSource Log { get; private set; }

    public static void Enable(BasePlugin plugin)
    {
        Log = plugin.Log;
        FikaEventDispatcher.SubscribeEvent<FikaNetworkManagerCreatedEvent>(OnNetworkManagerCreated);
        FikaEventDispatcher.SubscribeEvent<FikaRaidStartedEvent>(started => GuestTriggerPatch.OnRaidStarted(started.IsServer));
        FikaEventDispatcher.SubscribeEvent<FikaGameEndedEvent>(_ => OnGameEnded());

        MagazineSync.Enable();
        HitReactionSync.Enable();
        BotGrenadeSync.Enable();
        DocumentSync.Enable();
        ItemModeSync.Enable();
        ShooterRoles.Enable();

        var patches = new PatchManager(plugin);
        patches.AddPatches([
            new SpawnHandsPatch(),
            new ObservedHitPatch(),
            new TeleportPatch(),
            new ShotPatch(typeof(FikaPlayer)),
            new ShotPatch(typeof(FikaBot)),
            new ShotPatch(typeof(ObservedPlayer)),
            new DamagePacketPatch(typeof(FikaPlayer)),
            new DamagePacketPatch(typeof(ObservedPlayer)),
            new WorldShotPatch(),
            new HostDocumentsPatch(),
            new DocumentMovePatch(),
            new BotSettingsPatch(),
            new BossNamePatch(),
            new RoleNamePatch(),
            new GuestTriggerPatch(),
            new CorpsePacketPatch(),
            new CorpseUpdatePatch(),
        ]);
        patches.EnablePatches();
    }

    private static void OnNetworkManagerCreated(FikaNetworkManagerCreatedEvent created)
    {
        PacketHandlers.Register<MagazineChargePacket>(created.Manager, MagazineSync.Receive);
        PacketHandlers.Register<HitReactionPacket>(created.Manager, HitReactionSync.Receive);
        PacketHandlers.Register<BotJumpPacket>(created.Manager, BotJumpSync.Receive);
        PacketHandlers.Register<BotGrenadePacket>(created.Manager, BotGrenadeSync.Receive);
        PacketHandlers.Register<DocumentChoicePacket>(created.Manager, DocumentSync.Receive);
        PacketHandlers.Register<ItemModePacket>(created.Manager, ItemModeSync.Receive);
    }

    private static void OnGameEnded()
    {
        MagazineSync.Reset();
        DocumentSync.Reset();
        ItemModeSync.Reset();
        ObservedCorpseSync.Reset();
        GuestTriggerPatch.Reset();
    }
}
