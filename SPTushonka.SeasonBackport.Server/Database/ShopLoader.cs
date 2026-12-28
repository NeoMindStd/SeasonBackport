using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Game;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.Preload + 2)]
public sealed class ShopLoader(ShopTable shopTable, ModDatabase database) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var known = shopTable.Content;
        var added = database.Load<ShopContent>("shop/content.json");
        AddOrReplace(known.Offers, added.Offers, offer => offer.Id);
        AddOrReplace(known.Prices, added.Prices, price => price.Id);
        AddOrReplace(known.Pages, added.Pages, page => page.Id);
        AddOrReplace(known.Menu, added.Menu, tab => tab.Id);

        foreach (var (language, texts) in added.Locale)
        {
            if (!known.Locale.TryGetValue(language, out var knownTexts))
            {
                continue;
            }

            foreach (var (key, text) in texts)
            {
                knownTexts.TryAdd(key, text);
            }
        }

        return Task.CompletedTask;
    }

    private static void AddOrReplace<T>(List<T> known, List<T> added, Func<T, MongoId> getId)
    {
        foreach (var entry in added)
        {
            var index = known.FindIndex(existing => getId(existing) == getId(entry));
            if (index < 0)
            {
                known.Add(entry);
            }
            else
            {
                known[index] = entry;
            }
        }
    }
}
