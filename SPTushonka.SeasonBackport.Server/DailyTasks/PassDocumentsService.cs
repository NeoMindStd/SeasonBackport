using SPTarkov.Common.Extensions;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.BattlePass;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SPTushonka.SeasonBackport.Server.DailyTasks;

/// <summary>
///     Gives repeatable tasks the documents of the battle pass a player has selected
/// </summary>
[Injectable]
public sealed class PassDocumentsService(SeasonTable seasonTable, ProfileHelper profileHelper)
{
    private const string SelectedPass = "seasonBackportSelectedBattlePass";

    /// <summary>
    ///     Remember the battle pass a player has selected
    /// </summary>
    /// <param name="passId">Id of the battle pass</param>
    /// <param name="sessionId">Session id of the player</param>
    public void Select(string passId, MongoId sessionId)
    {
        foreach (var pass in seasonTable.BattlePass.BattlePasses)
        {
            if (pass.Id.ToString() == passId)
            {
                profileHelper.GetFullProfile(sessionId).GetExtensionData()[SelectedPass] = passId;
            }
        }
    }

    /// <summary>
    ///     Replace the documents of other battle passes in the rewards of repeatable tasks
    /// </summary>
    /// <param name="groups">Groups of repeatable tasks</param>
    /// <param name="sessionId">Session id of the player</param>
    /// <returns>True when a reward has changed</returns>
    public bool ReplaceDocuments(List<PmcDataRepeatableQuest>? groups, MongoId sessionId)
    {
        var replacements = GetReplacements(sessionId);
        var isChanged = false;
        foreach (var group in groups ?? [])
        {
            foreach (var quest in group.ActiveQuests ?? [])
            {
                foreach (var reward in quest.Rewards?.GetValueOrDefault("Success") ?? [])
                {
                    foreach (var item in reward.Items ?? [])
                    {
                        if (replacements.TryGetValue(item.Template, out var document))
                        {
                            item.Template = document;
                            isChanged = true;
                        }
                    }
                }
            }
        }

        return isChanged;
    }

    private Dictionary<MongoId, MongoId> GetReplacements(MongoId sessionId)
    {
        Dictionary<MongoId, MongoId> replacements = [];
        var selected = GetSelected(sessionId);
        if (selected is null)
        {
            return replacements;
        }

        foreach (var pass in seasonTable.BattlePass.BattlePasses)
        {
            if (pass.Id == selected.Id)
            {
                continue;
            }

            // Every pass lists the same kinds of documents in the same order
            for (var i = 0; i < Math.Min(pass.Documents.Count, selected.Documents.Count); i++)
            {
                replacements[pass.Documents[i].ItemId] = selected.Documents[i].ItemId;
            }
        }

        return replacements;
    }

    private BattlePass? GetSelected(MongoId sessionId)
    {
        var saved = profileHelper.GetFullProfile(sessionId).GetExtensionData().GetValueOrDefault(SelectedPass)?.ToString();
        BattlePass? active = null;
        foreach (var pass in seasonTable.BattlePass.BattlePasses)
        {
            if (pass.Id.ToString() == saved)
            {
                return pass;
            }

            if (active is null && pass.GetExtensionData().GetValueOrDefault("status")?.ToString() == "active")
            {
                active = pass;
            }
        }

        return active;
    }
}
