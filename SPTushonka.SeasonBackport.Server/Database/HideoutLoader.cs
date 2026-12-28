using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Hideout;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public sealed class HideoutLoader(HideoutTable hideoutTable, ModDatabase database) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        hideoutTable.Production.Recipes.AddRange(database.Load<HideoutProductionData>("hideout/production.json").Recipes);
        hideoutTable.Customisation.Globals.AddRange(database.Load<HideoutCustomisation>("hideout/customisation.json").Globals);
        return Task.CompletedTask;
    }
}
