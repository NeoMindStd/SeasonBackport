using System;
using System.Runtime.InteropServices;
using EFT;
using Il2CppInterop.Runtime;

namespace SPTushonka.SeasonBackport.Bots.Doors;

internal sealed class DoorSurroundings(BotOwner owner)
{
    private static readonly int _voxelOffset = GetOffset<BotVoxelesPersonalData>("<CurVoxel>k__BackingField");
    private static readonly int _moverStateOffset = GetOffset<BotMoverStateMachine>("<CurrentMoverState>k__BackingField");

    private readonly BotVoxelesPersonalData _voxels = owner.VoxelesPersonalData;
    private readonly BotMoverStateMachine _mover = owner.Mover._moverStateMachine;

    private DoorLinkState[] _links;
    private IntPtr _voxel;
    private EBotMoverState _moverState;
    private IntPtr _moverStatePointer;

    public DoorLinkState[] Links
    {
        get
        {
            var voxel = Marshal.ReadIntPtr(_voxels.Pointer, _voxelOffset);
            if (_links == null || voxel != _voxel)
            {
                _voxel = voxel;
                _links = DoorLinks.Get(owner.NearDoorData.CurrentDoorLinks());
            }

            return _links;
        }
    }

    public EBotMoverState MoverState
    {
        get
        {
            var pointer = Marshal.ReadIntPtr(_mover.Pointer, _moverStateOffset);
            if (pointer != _moverStatePointer)
            {
                _moverStatePointer = pointer;
                _moverState = _mover.CurrentMoverState.State;
            }

            return _moverState;
        }
    }

    private static int GetOffset<T>(string field)
    {
        return (int)IL2CPP.il2cpp_field_get_offset(IL2CPP.GetIl2CppField(Il2CppClassPointerStore<T>.NativeClassPtr, field));
    }
}
