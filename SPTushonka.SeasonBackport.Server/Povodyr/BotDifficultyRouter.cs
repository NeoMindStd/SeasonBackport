using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Spt.Tables;
using SPTarkov.Server.Core.Utils;
using SPTushonka.SeasonBackport.Server.Database;

namespace SPTushonka.SeasonBackport.Server.Povodyr;

// The server only lists the difficulties of roles that it has a name for
[Injectable(TypePriority = OnLoadOrder.Routers + 1)]
public sealed class BotDifficultyRouter(JsonUtil jsonUtil, BotTable botTable, ModDatabase database)
    : DynamicRouter(
        jsonUtil,
        [
            new RouteAction<EmptyRequestData>(
                "/singleplayer/settings/bot/difficulties",
                (_, _, _, output, _) => ValueTask.FromResult(AddRoles(output!, jsonUtil, botTable, database))
            ),
        ]
    )
{
    private static string AddRoles(string output, JsonUtil jsonUtil, BotTable botTable, ModDatabase database)
    {
        var difficulties = jsonUtil.Deserialize<Dictionary<string, Dictionary<string, DifficultyCategories>>>(output);
        if (difficulties is null)
        {
            return output;
        }

        foreach (var role in BotsLoader.GetRoles(database, "types"))
        {
            difficulties[role] = botTable.Types[role]!.BotDifficulty;
        }

        foreach (var role in BotsLoader.GetRoles(database, "difficulties"))
        {
            difficulties[role] = database.Load<Dictionary<string, DifficultyCategories>>(
                System.IO.Path.Combine("bots", "difficulties", $"{role}.json")
            );
        }

        return jsonUtil.Serialize(difficulties) ?? output;
    }
}
