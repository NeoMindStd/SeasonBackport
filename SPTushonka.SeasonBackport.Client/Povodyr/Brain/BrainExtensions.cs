using SPTushonka.SeasonBackport.Bots;

namespace SPTushonka.SeasonBackport.Povodyr.Brain;

internal static class BrainExtensions
{
    extension(BaseBrain brain)
    {
        public void Switch(int index, bool isOn)
        {
            if (isOn)
            {
                brain.ActivateLayer(index);
            }
            else
            {
                brain.DeactivateLayer(index);
            }
        }

        public void Discard(int index)
        {
            var layer = brain._layers[index];
            brain.DeactivateLayer(index);
            brain._layers.Remove(index);
            layer.TryCast<BaseWedgeLayer>()?._boss.Dispose();
            layer.Dispose();
        }
    }

    // Only a squad with a boss takes turns between looking and holding
    extension(BaseWedgeLayer layer)
    {
        public bool WannaChangeLook(bool isShooting)
        {
            var tactics = layer._boss.BossLogic;
            return !tactics.IsLocal && tactics.WannaChangeLook(isShooting);
        }

        public AICoreActionResult<BotLogicDecision, CoreActionResultParams> LookOrHoldPosition(
            string reason,
            float nextHold,
            float nextLook
        )
        {
            return layer._boss.BossLogic.IsLocal
                ? LayerResult.Do(BotLogicDecision.holdPosition, reason)
                : layer.LookOrHold(reason, nextHold, nextLook);
        }
    }
}
