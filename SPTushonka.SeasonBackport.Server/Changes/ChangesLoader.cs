using System.Text.Json;
using SPTarkov.Common.Models.Logging;
using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Spt.Config;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Utils;
using SPTushonka.SeasonBackport.Server.Database;

namespace SPTushonka.SeasonBackport.Server.Changes;

[Injectable(TypePriority = OnLoadOrder.Preload + 4)]
public sealed class ChangesLoader(
    ISptLogger<ChangesLoader> logger,
    ModDatabase database,
    TemplateTable templateTable,
    GlobalTable globalTable,
    BotTable botTable,
    TradersTable tradersTable,
    ShopTable shopTable,
    HideoutTable hideoutTable,
    LocaleTable localeTable,
    AirdropConfig airdropConfig,
    QuestConfig questConfig,
    SeasonalEventConfig seasonalEventConfig
) : IOnLoad
{
    public Task OnLoadAsync(CancellationToken cancellationToken)
    {
        var options = JsonUtil.JsonSerializerOptionsNoIndent!;
        Apply("changes", new ChangeMerger(options, ListChange.Add));
        Apply("removals", new ChangeMerger(options, ListChange.Remove));
        Apply("replacements", new ChangeMerger(options, ListChange.Replace));
        return Task.CompletedTask;
    }

    private void Apply(string kind, ChangeMerger merger)
    {
        var root = Path.Combine(database.DataFolder, kind);
        foreach (var file in Directory.EnumerateFiles(root, "*.json", SearchOption.AllDirectories))
        {
            var path = Path.GetRelativePath(root, file).Split(Path.DirectorySeparatorChar);
            using var stream = File.OpenRead(file);
            var change = JsonSerializer.Deserialize<JsonElement>(stream);
            if (path is ["database", "locales", "global", _])
            {
                AddTexts(Path.GetFileNameWithoutExtension(file), change);
                continue;
            }

            object? known = path switch
            {
                ["configs", "airdrop.json"] => airdropConfig,
                ["configs", "quest.json"] => questConfig,
                ["configs", "seasonalevents.json"] => seasonalEventConfig,
                ["database", "globals.json"] => globalTable,
                ["database", "templates", _] => templateTable,
                ["database", "shop", _] => shopTable,
                ["database", "hideout", _] => hideoutTable,
                ["database", "traders", var trader, _] => tradersTable.GetTrader(trader),
                ["database", "bots", "types", var type] => botTable.Types.GetValueOrDefault(type[..type.IndexOf('.')]),
                _ => null,
            };
            if (known is null)
            {
                logger.Warning($"The changes of patch 1.4 in {Path.Combine(path)} have no place in this server, they are skipped");
                continue;
            }

            if (path is ["configs", ..] or [_, "globals.json"] or [_, "bots", ..])
            {
                merger.MergeInto(known, change);
            }
            else
            {
                merger.SetField(known, Path.GetFileNameWithoutExtension(file), change);
            }
        }
    }

    private void AddTexts(string language, JsonElement change)
    {
        var texts = change.Deserialize<Dictionary<string, string>>()!;
        foreach (var (other, locale) in localeTable.Global)
        {
            locale.AddTransformer(known =>
            {
                foreach (var (key, text) in texts)
                {
                    if (other == language || string.IsNullOrEmpty(known?.GetValueOrDefault(key)))
                    {
                        known?[key] = text;
                    }
                }

                return known;
            });
        }
    }
}
