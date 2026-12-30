using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Callbacks;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.DI.Routing;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Models.Eft.Quests;
using SPTarkov.Server.Core.Models.Enums;
using SPTarkov.Server.Core.Utils;

namespace SPTushonka.SeasonBackport.Server.DailyTasks;

[Injectable(TypePriority = OnLoadOrder.Routers)]
public sealed class SelectedPassRouter(JsonUtil jsonUtil, HttpResponseUtil httpResponseUtil, PassDocumentsService passDocuments)
    : DynamicRouter(
        jsonUtil,
        [
            new RouteAction<EmptyRequestData>(
                "/client/battle-pass/",
                (url, _, sessionId, _, _) =>
                {
                    if (url.Split('/') is [_, "client", "battle-pass", var passId, "activate"])
                    {
                        passDocuments.Select(passId, sessionId);
                    }

                    return ValueTask.FromResult(httpResponseUtil.NullResponse());
                }
            ),
        ]
    ) { }

[Injectable(TypePriority = OnLoadOrder.Routers + 1)]
public sealed class RepeatableTasksRouter(
    JsonUtil jsonUtil,
    ProfileHelper profileHelper,
    QuestCallbacks questCallbacks,
    PassDocumentsService passDocuments
)
    : StaticRouter(
        jsonUtil,
        [
            new RouteAction<EmptyRequestData>(
                "/client/repeatalbeQuests/activityPeriods",
                (url, info, sessionId, output, _) =>
                    passDocuments.ReplaceDocuments(profileHelper.GetPmcProfile(sessionId)?.RepeatableQuests, sessionId)
                        ? questCallbacks.ActivityPeriods(url, info, sessionId)
                        : ValueTask.FromResult(output!)
            ),
        ]
    ) { }

// Only the first router with an item event gets it
[Injectable(TypePriority = OnLoadOrder.Routers - 1)]
public sealed class RepeatableTaskChangeRouter(QuestCallbacks questCallbacks, PassDocumentsService passDocuments)
    : ItemEventRouter([
        new ItemRouteAction<RepeatableQuestChangeRequest>(
            ItemEventActions.REPEATABLE_QUEST_CHANGE,
            async (_, pmcData, body, sessionId, _, _) =>
            {
                var output = await questCallbacks.ChangeRepeatableQuest(pmcData, body, sessionId);
                passDocuments.ReplaceDocuments(pmcData.RepeatableQuests, sessionId);
                passDocuments.ReplaceDocuments(output.ProfileChanges[sessionId].RepeatableQuests, sessionId);
                return output;
            }
        ),
    ]) { }
