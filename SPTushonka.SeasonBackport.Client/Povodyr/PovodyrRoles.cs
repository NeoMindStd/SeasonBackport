using System.Collections.Generic;
using EFT;
using SPTushonka.SeasonBackport.Json;
using Il2CppGeneric = Il2CppSystem.Collections.Generic;

namespace SPTushonka.SeasonBackport.Povodyr;

public static class PovodyrRoles
{
    public const WildSpawnType Boss = (WildSpawnType)86;
    public const WildSpawnType Follower = (WildSpawnType)87;
    public const WildSpawnType Phantom = (WildSpawnType)88;

    private static readonly Dictionary<WildSpawnType, string> Names = new()
    {
        [Boss] = "bossPovadyr",
        [Follower] = "followerPovadyr",
        [Phantom] = "followerPovadyrPhantom",
    };

    public static bool Contains(WildSpawnType role)
    {
        return Names.ContainsKey(role);
    }

    internal static void AddNames()
    {
        EnumNames.Inject(Names);
    }

    internal static void AddSettings()
    {
        EnumNames.Refresh(Names);

        WildSpawnTypeExtension._spawnTypeSettings[Boss] = new WildSpawnTypeSettings(
            true,
            true,
            false,
            WildSpawnTypeExtension.SCAV_ROLE_BOSS
        );
        WildSpawnTypeExtension._spawnTypeSettings[Follower] = CreateFollowerSettings();
        WildSpawnTypeExtension._spawnTypeSettings[Phantom] = CreateFollowerSettings();

        foreach (var role in Names.Keys)
        {
            ExcludeDifficulties(role);
        }

        if (WildSpawnTypeExtension._isInited)
        {
            AddGroup();
        }
    }

    // The game asks for its setup before every raid and only runs it once
    internal static void AddGroup()
    {
        if (WildSpawnTypeExtension.ComparableCache.ContainsKey(Boss))
        {
            return;
        }

        var group = new Il2CppGeneric.List<WildSpawnType>();
        foreach (var role in Names.Keys)
        {
            group.Add(role);
        }

        WildSpawnTypeExtension.SubInitList(group);
    }

    private static WildSpawnTypeSettings CreateFollowerSettings()
    {
        return new WildSpawnTypeSettings(false, true, false, WildSpawnTypeExtension.SCAV_ROLE_FOLLOWER);
    }

    private static void ExcludeDifficulties(WildSpawnType role)
    {
        var difficulties = new Il2CppGeneric.List<BotDifficulty>();
        difficulties.Add(BotDifficulty.easy);
        difficulties.Add(BotDifficulty.hard);
        difficulties.Add(BotDifficulty.impossible);
        BotInternalSettingsController.ExcludedDifficulties[role] = difficulties;
    }
}
