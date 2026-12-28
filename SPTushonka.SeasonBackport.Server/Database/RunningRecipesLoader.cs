using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Hideout;
using SPTarkov.Server.Core.Models.Enums.Hideout;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Servers;

namespace SPTushonka.SeasonBackport.Server.Database;

/// <summary>
///     Keeps a locked Christmas tree recipe visible while a player has it running.
///     Hidden recipes can't be collected and block the whole tree
/// </summary>
[Injectable(TypePriority = OnLoadOrder.SaveCallbacks + 1)]
public sealed class RunningRecipesLoader(SaveServer saveServer, HideoutTable hideoutTable) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        foreach (var recipe in hideoutTable.Production.Recipes)
        {
            if (recipe.AreaType == HideoutAreas.ChristmasIllumination && recipe.Locked == true)
            {
                Update(recipe);
            }
        }

        return Task.CompletedTask;
    }

    private void Update(HideoutProduction recipe)
    {
        foreach (var profile in saveServer.GetProfiles().Values)
        {
            var pmc = profile.CharacterData?.PmcData;
            var unlocked = pmc?.UnlockedInfo?.UnlockedProductionRecipe;
            if (unlocked == null)
            {
                continue;
            }

            if (pmc?.Hideout?.Production?.ContainsKey(recipe.Id) == true)
            {
                unlocked.Add(recipe.Id);
            }
            else if (!HasQuest(recipe))
            {
                unlocked.Remove(recipe.Id);
            }
        }
    }

    private static bool HasQuest(HideoutProduction recipe)
    {
        foreach (var requirement in recipe.Requirements ?? [])
        {
            if (requirement.Type == "QuestComplete")
            {
                return true;
            }
        }

        return false;
    }
}
