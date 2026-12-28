using System;
using System.Collections.Generic;
using EFT;
using EFT.SeasonBP;
using JsonType;
using DocumentCollection = Il2CppSystem.Collections.Generic.IReadOnlyCollection<EFT.SeasonBP.BattlePassDocumentScheme>;
using Limits = Il2CppSystem.Collections.Generic.Dictionary<EFT.MongoID, EFT.Profile.BattlePassDocumentLimitData>;
using LimitsView = Il2CppSystem.Collections.Generic.IReadOnlyDictionary<EFT.MongoID, EFT.Profile.BattlePassDocumentLimitData>;

namespace SPTushonka.SeasonBackport.Screens.Passes;

public static class RaidDocuments
{
    /// <summary>
    ///     Runs before the documents of the own player spawn, when there is more than one pass
    /// </summary>
    public static event Action<Player, BattlePass> PassSelected;

    /// <summary>
    ///     Leaves only the limit of one pass in the profile. The game counts documents against the first one
    /// </summary>
    /// <param name="profile">Profile of the player in the raid</param>
    /// <param name="passId">Pass to keep</param>
    public static void KeepLimit(Profile profile, MongoID passId)
    {
        var limits = profile.BattlePassDocumentLimits.TryCast<Limits>();
        if (limits == null || !limits.ContainsKey(passId))
        {
            return;
        }

        var selected = new Limits();
        selected.Add(passId, limits[passId]);
        profile.BattlePassDocumentLimits = selected.Cast<LimitsView>();
    }

    public static List<string> GetTemplateIds(BattlePass pass)
    {
        List<string> templateIds = [];
        var count = pass.Documents.Cast<DocumentCollection>().Count;
        for (var i = 0; i < count; i++)
        {
            templateIds.Add(pass.Documents[i].TemplateId.ToString());
        }

        return templateIds;
    }

    // Returns the loot from before the change, or null when nothing changed
    internal static List<JsonLootItem> KeepSelected(GameWorld world, Player player)
    {
        SeasonPasses.Load();
        if (!player.IsYourPlayer || SeasonPasses.Storage == null || SeasonPasses.Storage.BattlePasses.Count < 2)
        {
            return null;
        }

        var pass = SeasonPasses.FindSelected();
        if (pass == null)
        {
            return KeepLoot(world, []);
        }

        KeepLimit(player.Profile, pass.Id);
        PassSelected?.Invoke(player, pass);
        return KeepLoot(world, GetTemplateIds(pass));
    }

    internal static void Restore(GameWorld world, List<JsonLootItem> loot)
    {
        if (loot == null)
        {
            return;
        }

        world._battlePassDocumentLootItems.Clear();
        foreach (var document in loot)
        {
            world._battlePassDocumentLootItems.Add(document);
        }
    }

    private static List<JsonLootItem> KeepLoot(GameWorld world, List<string> templateIds)
    {
        List<JsonLootItem> all = [];
        var loot = world._battlePassDocumentLootItems;
        for (var i = 0; i < loot.Count; i++)
        {
            all.Add(loot[i]);
        }

        for (var i = all.Count - 1; i >= 0; i--)
        {
            if (!templateIds.Contains(all[i].Item.TemplateId.ToString()))
            {
                loot.RemoveAt(i);
            }
        }

        return all;
    }
}
