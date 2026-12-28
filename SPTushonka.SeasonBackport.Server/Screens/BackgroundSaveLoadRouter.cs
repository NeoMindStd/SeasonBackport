using SPTarkov.Common.Extensions;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.Profile;

namespace SPTushonka.SeasonBackport.Server.Screens;

[Injectable(TypePriority = OnLoadOrder.Routers)]
public sealed class BackgroundSaveLoadRouter : SaveLoadRouter
{
    private const string DefaultBackgroundSet = "seasonBackportBackgroundSet";
    private static readonly MongoId EndOfTheLine = new("6b1bb1374163ba53b00ef049");

    protected override List<HandledRoute> GetHandledRoutes()
    {
        return [new HandledRoute("seasonbackport-background", false)];
    }

    protected override SptProfile HandleLoadInternal(SptProfile profile)
    {
        var pmc = profile.CharacterData?.PmcData;
        if (pmc?.Info is null || profile.GetExtensionData().ContainsKey(DefaultBackgroundSet))
        {
            return profile;
        }

        pmc.MetaCustomization ??= new MetaCustomization();
        pmc.MetaCustomization.Environment = EndOfTheLine;
        profile.AddToExtensionData(DefaultBackgroundSet, true);
        return profile;
    }
}
