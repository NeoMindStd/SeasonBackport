using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.DI;
using SPTarkov.Server.Core.DI.Routing;

namespace SPTushonka.SeasonBackport.Server.ItemModes;

[Injectable(TypePriority = OnLoadOrder.Routers)]
public sealed class ItemModeItemEventRouter(ItemModeService itemModeService)
    : ItemEventRouter([
        new ItemRouteAction<SetFireModeRequest>(
            "SetFireMode",
            (_, _, body, sessionId, output, _) => ValueTask.FromResult(itemModeService.SetFireMode(body, sessionId, output))
        ),
        new ItemRouteAction<SetSightModeRequest>(
            "SetSightMode",
            (_, _, body, sessionId, output, _) => ValueTask.FromResult(itemModeService.SetSightMode(body, sessionId, output))
        ),
        new ItemRouteAction<SetLightStateRequest>(
            "SetLightState",
            (_, _, body, sessionId, output, _) => ValueTask.FromResult(itemModeService.SetLightState(body, sessionId, output))
        ),
    ]) { }
