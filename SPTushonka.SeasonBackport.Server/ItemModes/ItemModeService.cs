using SPTarkov.DI.Annotations;
using SPTarkov.Server.Core.Helpers.Profile;
using SPTarkov.Server.Core.Models.Common;
using SPTarkov.Server.Core.Models.Eft.Common.Tables;
using SPTarkov.Server.Core.Models.Eft.ItemEvent;
using SPTarkov.Server.Core.Utils;

namespace SPTushonka.SeasonBackport.Server.ItemModes;

[Injectable]
public sealed class ItemModeService(InventoryHelper inventoryHelper, HttpResponseUtil httpResponseUtil)
{
    private const int MaxScopes = 8;

    public ItemEventRouterResponse SetFireMode(SetFireModeRequest request, MongoId sessionId, ItemEventRouterResponse output)
    {
        var upd = FindUpd(request, sessionId);
        if (upd is null || string.IsNullOrEmpty(request.FireMode))
        {
            return Fail(request, output);
        }

        upd.FireMode = new UpdFireMode { FireMode = request.FireMode };
        return output;
    }

    public ItemEventRouterResponse SetLightState(SetLightStateRequest request, MongoId sessionId, ItemEventRouterResponse output)
    {
        var upd = FindUpd(request, sessionId);
        if (upd is null)
        {
            return Fail(request, output);
        }

        upd.Light = new UpdLight { IsActive = request.IsActive, SelectedMode = request.SelectedMode };
        return output;
    }

    public ItemEventRouterResponse SetSightMode(SetSightModeRequest request, MongoId sessionId, ItemEventRouterResponse output)
    {
        var upd = FindUpd(request, sessionId);
        if (upd is null || request.ScopeIndex is < 0 or >= MaxScopes)
        {
            return Fail(request, output);
        }

        upd.Sight ??= new UpdSight();
        List<int> modes = [.. upd.Sight.ScopesSelectedModes ?? []];
        List<int> calibration = [.. upd.Sight.ScopesCurrentCalibPointIndexes ?? []];
        while (modes.Count <= request.ScopeIndex)
        {
            modes.Add(0);
        }

        while (calibration.Count < modes.Count)
        {
            calibration.Add(0);
        }

        modes[request.ScopeIndex] = request.Mode;
        upd.Sight.ScopesSelectedModes = modes;
        upd.Sight.ScopesCurrentCalibPointIndexes = calibration;
        upd.Sight.SelectedScope = request.ScopeIndex;
        return output;
    }

    private Upd? FindUpd(ItemModeRequest request, MongoId sessionId)
    {
        if (request.Item is null)
        {
            return null;
        }

        var items = inventoryHelper.GetOwnerInventoryItems(request, request.Item.Value, sessionId).From;
        var item = items?.Find(candidate => candidate.Id == request.Item.Value);
        return item is null ? null : item.Upd ??= new Upd();
    }

    private ItemEventRouterResponse Fail(ItemModeRequest request, ItemEventRouterResponse output)
    {
        return httpResponseUtil.AppendErrorToOutput(output, $"Unable to change the mode of item {request.Item}");
    }
}
