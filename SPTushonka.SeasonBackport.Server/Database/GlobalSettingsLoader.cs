using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public sealed class GlobalSettingsLoader(GlobalTable globalTable, ModDatabase database) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var added = database.Load<GlobalSettingsAdditions>("globalSettings.json");
        ExtraFields.AddMissing(globalTable.Configuration.Airdrop, added.Airdrop);
        ExtraFields.AddMissing(globalTable.Configuration.ExtensionsSettings, added.ExtensionsSettings);
        return Task.CompletedTask;
    }
}

public sealed record GlobalSettingsAdditions(Dictionary<string, object> Airdrop, Dictionary<string, object> ExtensionsSettings);
