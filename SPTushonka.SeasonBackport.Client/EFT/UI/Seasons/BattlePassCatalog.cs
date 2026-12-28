using System.Collections.Generic;
using SPTushonka.SeasonBackport.Screens.Passes;

namespace EFT.UI.Seasons;

internal static class BattlePassCatalog
{
    private static readonly BattlePassDescriptor _default = new()
    {
        ListItem = "Default",
        CardHoverSound = EUISoundType.ButtonOver,
        CardClickSound = EUISoundType.ButtonClick,
    };

    private static readonly Dictionary<string, BattlePassDescriptor> _byId = CreateIndex(
        new BattlePassDescriptor
        {
            BattlePassId = "6a27da69f3610ccfe5e71ab5",
            ListItem = "SeasonOne",
            CardHoverSound = EUISoundType.ButtonOver,
            CardClickSound = EUISoundType.SeasonWidgetButtonClick,
        },
        new BattlePassDescriptor
        {
            BattlePassId = "6ae36cee900903a740f5b95b",
            MenuWidget = "SeasonTwoWidget",
            ListItem = "SeasonTwo",
            HubView = "SeasonTwoHub",
            CardHoverSound = PassSounds.CardHover,
            CardClickSound = PassSounds.WidgetClick,
        }
    );

    public static BattlePassDescriptor Get(string id)
    {
        return id != null && _byId.TryGetValue(id, out var descriptor) ? descriptor : _default;
    }

    private static Dictionary<string, BattlePassDescriptor> CreateIndex(params BattlePassDescriptor[] battlePasses)
    {
        Dictionary<string, BattlePassDescriptor> index = [];
        foreach (var descriptor in battlePasses)
        {
            index.Add(descriptor.BattlePassId, descriptor);
        }

        return index;
    }
}
