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
}
