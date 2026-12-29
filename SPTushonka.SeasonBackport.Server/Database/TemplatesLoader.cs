using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Quests;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public sealed class TemplatesLoader(TemplateTable templateTable, ModDatabase database) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        AddMissing(templateTable.Quests, database.Load<Dictionary<MongoId, Quest>>("templates/quests.json"));
        AddMissing(templateTable.QuestVariables, database.Load<Dictionary<MongoId, QuestVariableGroup>>("templates/questVariables.json"));
        AddMissing(templateTable.QuestChains.Elements, database.Load<QuestChainsResponse>("templates/questChains.json").Elements);
        AddMissing(templateTable.Customization, database.Load<Dictionary<MongoId, CustomizationItem>>("templates/customization.json"));

        templateTable.CustomisationStorage.AddRange(database.Load<List<CustomisationStorage>>("templates/customisationStorage.json"));
        templateTable.Achievements.AddRange(database.Load<List<Achievement>>("templates/achievements.json"));
        templateTable.CustomAchievements.AddRange(database.Load<List<Achievement>>("templates/customAchievements.json"));
        templateTable.Tapes.AddRange(database.Load<List<SubtitleGroupData>>("templates/tapes.json"));
        templateTable.VariableGroups.AddRange(database.Load<List<VariableGroupData>>("templates/variableGroups.json"));
        return Task.CompletedTask;
    }

    private static void AddMissing<T>(Dictionary<MongoId, T>? known, Dictionary<MongoId, T>? added)
    {
        foreach (var (id, entry) in added ?? [])
        {
            known?.TryAdd(id, entry);
        }
    }
}
