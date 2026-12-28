using UnityEngine;

namespace SPTushonka.SeasonBackport.MultiSelect;

public sealed class FormationPlace(SelectedItem entry, RectInt area, ItemRotation rotation)
{
    public SelectedItem Entry { get; } = entry;
    public RectInt Area { get; } = area;
    public ItemRotation Rotation { get; } = rotation;
    public LocationInGrid Location => new(Area.x, Area.y, Rotation);
}
