using System;
using System.Collections.Generic;
using Audio.Effects;
using BepInEx.Unity.IL2CPP;
using EFT;
using EFT.Airdrop;
using EFT.Game.Spawning;
using EFT.InputSystem;
using EFT.Interactive;
using EFT.InventoryLogic;
using EFT.NextObservedPlayer;
using EFT.Quests;
using EFT.SeasonalPerks;
using EFT.UI.Matchmaker;
using EFT.UI.Ragfair;
using EFT.UI.Screens;
using SPTushonka.SeasonBackport.Json;

namespace SPTushonka.SeasonBackport.Enums;

internal static class EnumsFeature
{
    public static void Enable()
    {
        Add<EHearingMixerParameter>(17, "EchoLowpassFreq");
        Add<BotLogicDecision>(104, "untarSeasonPatrol", "debugDoorsTest");
        Add<DebugBotDesition>(33, "doorsTest");
        Add<EAICalcSystem>(37, "DoorOpenCarveCovers");
        Add<EBotInfoMode>(7, "UntarState", "Doors");
        Add<PatrolType>(4, "untarSeasons", "untarRandomPointSeasons", "untarSeasonsSniper");
        Add<EAirdropType>(4, "Un");
        Add<EHandsControllerType>(11, "MagazineCharge");
        Add<EInteractionType>(9, "OpenPadlock");
        Add<HandsChangePacket.EOperationType>(22, "CreateMagazineCharge", "MagazineChargeState");
        Add<NetworkMessageType>(120, "MsgTypeRpcShowHiddenLoot");
        Add<ERewardType>(26, "RagFairUnlock");
        Add<EPerkItemFilterField>(2, "Id");
        Add<MatchMakerSideSelectionScreen.EScavLockReason>(5, "ScavPlayDisabled");
        Add<RagFair.ERagFairStatus>(4, "LockedByQuest");
        AddSpawnCategories<ESpawnCategory>();
        AddSpawnCategories<ESpawnCategoryMask>();

        AddWithTables<ESkillId>(67, "BotSoundItemOperationsVolume");
        AddWithTables<ECommand>(156, "QuickAction");
        AddWithTables<EGameKey>(134, "QuickAction");
        AddWithTables<ERequirementState>(14, "NotUnEnemy");
        AddWithTables<EItemInfoButton>(55, "GpsExits", "GpsBtr", "GpsQuests", "SightMode", "FireMode", "LightMode", "LaserMode");
        AddWithTables<CommandMessageType>(104, "MagazineCharge", "DamageReaction", "ForceHitReaction");
        AddWithTables<EEftScreenType>(60, "BattlePassList", "BattlePassPurchase");
        AddWithTables<EPhraseTrigger>(
            118,
            "OnSwearingLight",
            "OnSwearingHard",
            "SelfDefenseCheckStart",
            "SelfDefenseCheckAdditional",
            "SelfDefenseConfirmed",
            "SelfDefenseRejected",
            "SelfDefenseCleared",
            "CheckpointApproach",
            "Disarm",
            "CeaseFire",
            "CeaseFireAll",
            "StopAiming",
            "LeaveRestrictedArea",
            "NoRunning",
            "SlowDown",
            "CheckpointBreach",
            "NonCompliance",
            "Unauthorized",
            "BackOff",
            "Compliance",
            "PatrolMove",
            "RespondToGunfire",
            "SupportAlly",
            "AreaSecure",
            "HVTSpotted",
            "HVTDown",
            "SniperDeploy",
            "SniperSpot",
            "SniperLost",
            "SniperRelocate",
            "QRFRequest",
            "QRFArrival",
            "QRFRedirect",
            "QRFExit",
            "FightEnd",
            "HealDone",
            "RequestOrders",
            "FightGood",
            "FightBad",
            "AccessViolation"
        );
    }

    private static void Add<T>(int first, params string[] names)
        where T : struct, Enum
    {
        EnumNames.Inject(Number<T>(first, names));
    }

    // Only these enums have name tables in the game
    private static void AddWithTables<T>(int first, params string[] names)
        where T : struct, Enum
    {
        var numbered = Number<T>(first, names);
        EnumNames.Inject(numbered);
        IL2CPPChainloader.Instance.Finished += () => EnumNames.Refresh(numbered);
    }

    private static void AddSpawnCategories<T>()
        where T : struct, Enum
    {
        EnumNames.Inject(
            new Dictionary<T, string>
            {
                [Convert<T>(256)] = "Season02Untar",
                [Convert<T>(512)] = "Season02UntarQrf",
                [Convert<T>(1024)] = "Season02UntarSecurity",
                [Convert<T>(2048)] = "Season02UntarSniper",
            }
        );
    }

    private static Dictionary<T, string> Number<T>(int first, string[] names)
        where T : struct, Enum
    {
        Dictionary<T, string> numbered = [];
        for (var i = 0; i < names.Length; i++)
        {
            numbered[Convert<T>(first + i)] = names[i];
        }

        return numbered;
    }

    private static T Convert<T>(int value)
        where T : struct, Enum
    {
        return (T)Enum.ToObject(typeof(T), value);
    }
}
