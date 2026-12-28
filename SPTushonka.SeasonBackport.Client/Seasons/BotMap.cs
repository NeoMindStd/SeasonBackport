using System.Collections.Generic;

namespace SPTushonka.SeasonBackport.Seasons;

/// <param name="LootZones">The bot zone of each group of loot points</param>
/// <param name="PlaceGroups">The part of the navmesh that a bot place belongs to, by its name</param>
public sealed record BotMap(string Scene, string Bundle, string[] LootZones, Dictionary<string, int> PlaceGroups);
