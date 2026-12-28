namespace SPTushonka.SeasonBackport.Seasons;

/// <param name="Removed">The groups that hold off rain and snow. The season prefab brings its own</param>
public sealed record SeasonMap(
    string Scene,
    string Bundle,
    string Prefab,
    SceneObject[] Replaced,
    AttachedProp[] Attached,
    SceneObject[] Removed,
    SceneObject[] Shown,
    MaterialSwap[] Materials,
    DoorAngle[] Doors,
    SwitchedComponent[] Switched,
    MovedProp[] Moved,
    string[] Grass,
    GroundPatch[] Ground
);
