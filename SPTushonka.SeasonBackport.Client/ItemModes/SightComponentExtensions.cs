using EFT.InventoryLogic;

namespace SPTushonka.SeasonBackport.ItemModes;

public static class SightComponentExtensions
{
    /// <summary>
    ///     Zoom of a mode, 1 when the sight does not have it
    /// </summary>
    /// <param name="sight">Sight to read</param>
    /// <param name="scopeIndex">Index of the scope on the sight</param>
    /// <param name="mode">Index of the mode</param>
    /// <returns>Zoom of the mode</returns>
    public static float GetScopeModeZoom(this SightComponent sight, int scopeIndex, int mode)
    {
        var zooms = sight._template.Zooms;
        if (scopeIndex >= 0 && scopeIndex < zooms.Length && mode >= 0 && mode < zooms[scopeIndex].Length)
        {
            return zooms[scopeIndex][mode];
        }

        ItemModesFeature.Log.LogError($"Wrong scope/mode index {scopeIndex}/{mode}");
        return 1f;
    }
}
