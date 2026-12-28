using System;
using Comfort.Common;
using EFT;

internal sealed class AIPlaceLogicPovadyrStageRaise(string eventName)
{
    public void Init(AIPlaceInfo place)
    {
        place.add_OnPlayerEnter((Action<Player>)OnPlayerEnter);
    }

    private void OnPlayerEnter(Player player)
    {
        if (!player.IsAI)
        {
            Raise();
        }
    }

    private void Raise()
    {
        Singleton<GlobalEventDispatcher>.Instance.AnyEvent(eventName);
    }
}
