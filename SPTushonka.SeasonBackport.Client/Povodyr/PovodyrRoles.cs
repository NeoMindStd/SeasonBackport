using System.Collections.Generic;
using EFT;
using Il2CppInterop.Runtime;
using Il2CppInterop.Runtime.Injection;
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
        Dictionary<string, object> names = [];
        foreach (var (role, name) in Names)
        {
            names[name] = (int)role;
        }

        EnumInjector.InjectEnumValues<WildSpawnType>(names);
    }

    internal static void AddSettings()
    {
        RefreshEnumHelper();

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
            AddToConverters(role);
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

    // The game fills these tables before the plugins load
    private static void RefreshEnumHelper()
    {
        EnumHelper<WildSpawnType>._nameValueMap = null;
        EnumHelper<WildSpawnType>._valueNameMap = null;
        EnumHelper<WildSpawnType>._serializationNames = null;
        EnumHelper<WildSpawnType>._localizationKeys = null;
        EnumHelper<WildSpawnType>.ByteLength = 0;
        EnumHelper<WildSpawnType>._minValue = 0;
        Il2CppType.From(typeof(EnumHelper<WildSpawnType>)).TypeInitializer.Invoke(null, null);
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

    private static void AddToConverters(WildSpawnType role)
    {
        foreach (var converter in EftJsonConverters.Converters)
        {
            var roles = converter.TryCast<EnumConverter<WildSpawnType>>();
            if (roles == null)
            {
                continue;
            }

            var name = Names[role];
            roles._table[roles._caseSensitive ? name : name.ToLowerInvariant()] = role;
            roles._table[((int)role).ToString()] = role;
            roles._backwardsTable[role] = name;
        }
    }
}
