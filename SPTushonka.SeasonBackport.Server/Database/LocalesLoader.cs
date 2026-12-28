using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Tables;

namespace SPTushonka.SeasonBackport.Server.Database;

[Injectable(TypePriority = OnLoadOrder.PostLoad)]
public sealed class LocalesLoader(LocaleTable localeTable, ModDatabase database) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var english = Load("en");
        foreach (var (language, locale) in localeTable.Global)
        {
            if (File.Exists(Path.Combine(database.DatabaseFolder, GetFile(language))))
            {
                var texts = Load(language);
                locale.AddTransformer(known => Replace(known, texts));
            }

            locale.AddTransformer(known => AddMissing(known, english));
        }

        return Task.CompletedTask;
    }

    private Dictionary<string, string> Load(string language)
    {
        return database.Load<Dictionary<string, string>>(GetFile(language));
    }

    private static string GetFile(string language)
    {
        return $"locales/global/{language}.json";
    }

    private static GlobalLocaleDictionary? Replace(GlobalLocaleDictionary? known, Dictionary<string, string> texts)
    {
        foreach (var (key, text) in texts)
        {
            known?[key] = text;
        }

        return known;
    }

    private static GlobalLocaleDictionary? AddMissing(GlobalLocaleDictionary? known, Dictionary<string, string> texts)
    {
        foreach (var (key, text) in texts)
        {
            known?.TryAdd(key, text);
        }

        return known;
    }
}
