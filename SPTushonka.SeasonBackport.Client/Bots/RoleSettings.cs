using EFT;
using Il2CppSystem.Collections.Generic;

namespace SPTushonka.SeasonBackport.Bots;

internal static class RoleSettings
{
    public static void Add(WildSpawnType role, WildSpawnTypeSettings settings, params BotDifficulty[] excludedDifficulties)
    {
        WildSpawnTypeExtension._spawnTypeSettings[role] = settings;

        var difficulties = new List<BotDifficulty>();
        foreach (var difficulty in excludedDifficulties)
        {
            difficulties.Add(difficulty);
        }

        BotInternalSettingsController.ExcludedDifficulties[role] = difficulties;
    }
}
