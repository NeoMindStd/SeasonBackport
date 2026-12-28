using System;
using System.Collections.Generic;
using EFT.Interactive;
using Il2CppList = Il2CppSystem.Collections.Generic.List<NavMeshDoorLink>;

namespace SPTushonka.SeasonBackport.Bots.Doors;

internal static class DoorLinks
{
    private static readonly Dictionary<IntPtr, DoorLinkState> _links = [];
    private static readonly Dictionary<IntPtr, List<DoorLinkState>> _linksByDoor = [];
    private static readonly Dictionary<IntPtr, DoorLinkState[]> _linksByVoxel = [];
    private static WorldInteractiveObjectInteract _onDoorStateChanged;

    public static IReadOnlyCollection<DoorLinkState> All
    {
        get { return _links.Values; }
    }

    public static void Add(NavMeshDoorLink link, Door door)
    {
        if (_links.ContainsKey(link.Pointer))
        {
            return;
        }

        var state = new DoorLinkState(link, door);
        _links.Add(link.Pointer, state);
        state.SwingArea.PrecalcEscapePoints();
        if (!state.HasDoor)
        {
            return;
        }

        if (!_linksByDoor.TryGetValue(door.Pointer, out var links))
        {
            links = [];
            _linksByDoor.Add(door.Pointer, links);
            _onDoorStateChanged ??= (Action<WorldInteractiveObject, EDoorState, EDoorState>)OnDoorStateChanged;
            door.add_OnDoorStateChanged(_onDoorStateChanged);
        }

        links.Add(state);
    }

    public static DoorLinkState Get(NavMeshDoorLink link)
    {
        if (!_links.TryGetValue(link.Pointer, out var state))
        {
            Add(link, link.Door);
            state = _links[link.Pointer];
        }

        return state;
    }

    public static DoorLinkState[] Get(Il2CppList links)
    {
        var count = links.Count;
        if (_linksByVoxel.TryGetValue(links.Pointer, out var states) && states.Length == count)
        {
            return states;
        }

        states = new DoorLinkState[count];
        for (var i = 0; i < count; i++)
        {
            states[i] = Get(links[i]);
        }

        _linksByVoxel[links.Pointer] = states;
        return states;
    }

    public static void Clear()
    {
        _links.Clear();
        _linksByDoor.Clear();
        _linksByVoxel.Clear();
    }

    private static void OnDoorStateChanged(WorldInteractiveObject door, EDoorState previous, EDoorState next)
    {
        if (!_linksByDoor.TryGetValue(door.Pointer, out var links))
        {
            return;
        }

        foreach (var link in links)
        {
            link.OnDoorStateChanged(previous, next);
        }
    }
}
