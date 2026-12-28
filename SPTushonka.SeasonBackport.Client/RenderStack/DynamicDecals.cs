using System;
using System.Collections.Generic;
using Il2CppInterop.Runtime.InteropTypes.Arrays;
using RenderStackStructure.Core.Collections;
using SPTushonka.SeasonBackport.Rendering;
using Unity.Mathematics;
using UnityEngine;
using Random = UnityEngine.Random;

namespace RenderStackStructure.DecalsStructure;

/// <summary>
///     Keeps the decals of shots, grenades and blood in one buffer. Decals on moving objects follow them
/// </summary>
public sealed class DynamicDecals : IDisposable
{
    private const float SameSurfaceMinDot = 0.9f;
    private const int NoSlot = -1;
    private const GraphicsBuffer.Target Structured = GraphicsBuffer.Target.Structured;

    private readonly TextureSamplerState _sampler;
    private readonly float _mipBias;
    private readonly List<Kind> _kinds = [];
    private readonly Dictionary<int, int> _kindIndexById = [];
    private readonly Dictionary<IntPtr, int> _parentIndexByTransform = [];
    private readonly List<int> _activeParents = [];
    private readonly List<DecalBatch> _stateBatches = [];
    private readonly List<DecalBatch> _batches = [];
    private DynamicDecalSet _requestedSet;
    private DynamicDecalSet _set;
    private Slot[] _slots;
    private Parent[] _parents;
    private GraphicsList<DecalData.InstanceData> _instances;
    private GraphicsList<DecalData.MaterialData> _materials;
    private GraphicsList<uint4> _indices;
    private Il2CppArrayBase<uint4> _words;
    private Texture2DListStorage _mainTextures;
    private Texture2DListStorage _bumpTextures;
    private int _fallbackKindIndex;
    private int _stamp;
    private bool _indicesDirty;
    private bool _disposed;

    public DynamicDecals(TextureSamplerState sampler, float mipBias, DynamicDecalSet set)
    {
        _sampler = sampler;
        _mipBias = mipBias;
        _requestedSet = set;
        Build(null);
    }

    /// <summary>
    ///     Changes when cameras have to record their draw calls again
    /// </summary>
    public int CommandVersion { get; private set; }

    public IReadOnlyList<DecalBatch> Batches => _batches;

    public void ProvideSet(DynamicDecalSet set)
    {
        _requestedSet = set;
    }

    public void LateUpdate()
    {
        if (_disposed)
        {
            return;
        }

        if (_set != _requestedSet)
        {
            Release();
            Build(_requestedSet);
            CommandVersion++;
        }

        if (UpdateResources())
        {
            CommandVersion++;
        }
    }

    public void Add(int id, Vector3 position, Vector3 normal, Transform parent)
    {
        if (_disposed)
        {
            return;
        }

        if (!_kindIndexById.TryGetValue(id, out var kindIndex))
        {
            kindIndex = _fallbackKindIndex;
        }

        if (kindIndex < 0)
        {
            return;
        }

        var kind = _kinds[kindIndex];
        var side = Random.Range(kind.MinSide, kind.MaxSide);
        var angle = kind.RandomRotation ? Random.Range(0f, 360f) : 0f;
        var rotation = Quaternion.FromToRotation(Vector3.up, normal) * Quaternion.AngleAxis(angle, Vector3.up);
        var up = rotation * Vector3.up;
        var matrix = Matrix4x4.TRS(position, rotation, new Vector3(side, kind.Depth, side));
        var index = FindSlot(kind.Slots, position, up, parent, _set.StackRadiusScale * side);
        ref var slot = ref _slots[index];
        _indicesDirty |= !slot.Active || _kinds[slot.KindIndex].BatchIndex != kind.BatchIndex;
        if (slot.HasParent)
        {
            UnlinkSlot(index);
        }

        slot.KindIndex = kindIndex;
        slot.HasParent = parent != null;
        slot.ParentIndex = slot.HasParent ? LinkSlot(parent, index) : 0;
        slot.LocalToParent = slot.HasParent ? parent.worldToLocalMatrix * matrix : Matrix4x4.identity;
        slot.Position = position;
        slot.Normal = up;
        slot.Stamp = ++_stamp;
        slot.Active = true;

        var instance = kind.Template;
        instance.LocalToWorld = matrix;
        instance.WorldToLocal = matrix.inverse;
        instance.UvStartEnd = GetTile(kind);
        _instances[index] = instance;
    }

    public void Clear()
    {
        if (_disposed)
        {
            return;
        }

        Array.Clear(_slots);
        Array.Clear(_parents);
        _parentIndexByTransform.Clear();
        _activeParents.Clear();
        _indicesDirty = true;
    }

    public void Dispose()
    {
        if (_disposed)
        {
            return;
        }

        _disposed = true;
        Release();
        CommandVersion++;
    }

    private static int GetCapacity(DynamicDecalGroup[] groups)
    {
        var capacity = 0;
        foreach (var group in groups)
        {
            capacity += group.Capacity;
        }

        return capacity;
    }

    private static Vector4 GetTile(in Kind kind)
    {
        var column = Random.Range(0, kind.TileColumns);
        var row = Random.Range(0, kind.TileRows);
        var width = 1f / kind.TileColumns;
        var height = 1f / kind.TileRows;
        return new Vector4(column * width, row * height, (column + 1) * width, (row + 1) * height);
    }

    private void Build(DynamicDecalSet set)
    {
        var groups = set?.Groups ?? [];
        var capacity = GetCapacity(groups);
        var words = (capacity + 3) / 4;
        _set = set;
        _slots = new Slot[capacity];
        _parents = new Parent[capacity];
        _mainTextures = new Texture2DListStorage(_sampler, true);
        _bumpTextures = new Texture2DListStorage(_sampler, true);
        _instances = new GraphicsList<DecalData.InstanceData>(capacity, Structured, 64);
        _materials = new GraphicsList<DecalData.MaterialData>(16, Structured, 16);
        _indices = new GraphicsList<uint4>(words, Structured, 16);
        var instance = default(DecalData.InstanceData);
        for (var i = 0; i < capacity; i++)
        {
            _instances.Add(ref instance);
        }

        var word = default(uint4);
        for (var i = 0; i < words; i++)
        {
            _indices.Add(ref word);
        }

        _words = _indices._data;

        AddKinds(groups);
        _fallbackKindIndex = set != null && _kindIndexById.TryGetValue(set.FallbackId, out var kindIndex) ? kindIndex : -1;
        _indicesDirty = true;
    }

    private void Release()
    {
        foreach (var batch in _stateBatches)
        {
            batch.Dispose();
        }

        _stateBatches.Clear();
        _batches.Clear();
        _kinds.Clear();
        _kindIndexById.Clear();
        _parentIndexByTransform.Clear();
        _activeParents.Clear();
        _mainTextures.Dispose();
        _bumpTextures.Dispose();
        _instances.Dispose();
        _materials.Dispose();
        _indices.Dispose();
    }

    private void AddKinds(DynamicDecalGroup[] groups)
    {
        var start = 0;
        foreach (var group in groups)
        {
            var slots = new RangeInt(start, group.Capacity);
            start += slots.length;
            foreach (var definition in group.Decals)
            {
                var kindIndex = AddKind(definition, slots);
                foreach (var id in definition.Ids)
                {
                    _kindIndexById[id] = kindIndex;
                }
            }
        }
    }

    private int AddKind(DynamicDecalDefinition definition, RangeInt slots)
    {
        if (slots.length == 0 || !DecalMaterial.TryRead(definition.Material, out var material))
        {
            return -1;
        }

        var parameters = material.Parameters;
        parameters.AlphaTexture.z = _mainTextures.Add(material.MainTexture);
        parameters.AlphaTexture.w = material.BumpTexture != null ? _bumpTextures.Add(material.BumpTexture) : -1;
        var template = material.Instance;
        template.MaterialIndex = (uint)_materials.Count;
        _materials.Add(ref parameters);
        _kinds.Add(new Kind(definition, template, GetBatchIndex(material.RenderState), slots));
        return _kinds.Count - 1;
    }

    private bool UpdateResources()
    {
        var changed = UpdateTextures();
        FollowParents();
        if (_indicesDirty)
        {
            changed |= RebuildIndices();
            _indicesDirty = false;
        }

        _instances.UpdateIfNeeded(out var instancesChanged);
        _materials.UpdateIfNeeded(out var materialsChanged);
        _indices.UpdateIfNeeded(out var indicesChanged);
        changed |= instancesChanged || materialsChanged || indicesChanged;
        foreach (var batch in _stateBatches)
        {
            changed |= batch.UpdateIfNeeded();
        }

        return changed;
    }

    private bool UpdateTextures()
    {
        _mainTextures.UpdateIfNeeded(out var mainChanged);
        _bumpTextures.UpdateIfNeeded(out var bumpChanged);
        return mainChanged || bumpChanged;
    }

    private int GetBatchIndex(DecalRenderState state)
    {
        for (var i = 0; i < _stateBatches.Count; i++)
        {
            if (_stateBatches[i].State.Equals(state))
            {
                return i;
            }
        }

        _stateBatches.Add(new DecalBatch(state, _mainTextures, _bumpTextures, _mipBias, _instances, _materials, _indices));
        return _stateBatches.Count - 1;
    }

    private int FindSlot(RangeInt slots, Vector3 position, Vector3 normal, Transform parent, float radius)
    {
        var free = NoSlot;
        var oldest = NoSlot;
        var oldestStacked = NoSlot;
        var stacked = 0;
        for (var i = slots.start; i < slots.end; i++)
        {
            ref var slot = ref _slots[i];
            if (!slot.Active)
            {
                if (free < 0)
                {
                    free = i;
                }

                continue;
            }

            if (oldest < 0 || slot.Stamp < _slots[oldest].Stamp)
            {
                oldest = i;
            }

            if ((slot.Position - position).sqrMagnitude > radius * radius || !IsSameSurface(slot, normal, parent))
            {
                continue;
            }

            stacked++;
            if (oldestStacked < 0 || slot.Stamp < _slots[oldestStacked].Stamp)
            {
                oldestStacked = i;
            }
        }

        if (_set.StackLimit > 0 && stacked >= _set.StackLimit)
        {
            return oldestStacked;
        }

        return free >= 0 ? free : oldest;
    }

    private bool IsSameSurface(in Slot slot, Vector3 normal, Transform parent)
    {
        if (Vector3.Dot(slot.Normal, normal) < SameSurfaceMinDot)
        {
            return false;
        }

        return slot.HasParent ? _parents[slot.ParentIndex].Transform == parent : parent == null;
    }

    private int LinkSlot(Transform transform, int index)
    {
        if (!_parentIndexByTransform.TryGetValue(transform.Pointer, out var parentIndex))
        {
            parentIndex = FindFreeParent();
            _parentIndexByTransform.Add(transform.Pointer, parentIndex);
            _activeParents.Add(parentIndex);
            _parents[parentIndex] = new Parent
            {
                Transform = transform,
                LocalToWorld = transform.localToWorldMatrix,
                FirstSlot = NoSlot,
            };
        }

        ref var parent = ref _parents[parentIndex];
        ref var slot = ref _slots[index];
        slot.PreviousSlot = NoSlot;
        slot.NextSlot = parent.FirstSlot;
        if (slot.NextSlot != NoSlot)
        {
            _slots[slot.NextSlot].PreviousSlot = index;
        }

        parent.FirstSlot = index;
        return parentIndex;
    }

    private int FindFreeParent()
    {
        var index = 0;
        while (_parents[index].Transform is not null)
        {
            index++;
        }

        return index;
    }

    private void UnlinkSlot(int index)
    {
        ref var slot = ref _slots[index];
        ref var parent = ref _parents[slot.ParentIndex];
        if (slot.PreviousSlot == NoSlot)
        {
            parent.FirstSlot = slot.NextSlot;
        }
        else
        {
            _slots[slot.PreviousSlot].NextSlot = slot.NextSlot;
        }

        if (slot.NextSlot != NoSlot)
        {
            _slots[slot.NextSlot].PreviousSlot = slot.PreviousSlot;
        }

        if (parent.FirstSlot == NoSlot)
        {
            RemoveParent(slot.ParentIndex);
        }
    }

    private void RemoveParent(int index)
    {
        _parentIndexByTransform.Remove(_parents[index].Transform.Pointer);
        _activeParents.Remove(index);
        _parents[index] = default;
    }

    private void FollowParents()
    {
        for (var i = _activeParents.Count - 1; i >= 0; i--)
        {
            var parentIndex = _activeParents[i];
            ref var parent = ref _parents[parentIndex];
            if (parent.Transform == null)
            {
                var next = parent.FirstSlot;
                while (next != NoSlot)
                {
                    var index = next;
                    next = _slots[index].NextSlot;
                    _slots[index] = default;
                }

                RemoveParent(parentIndex);
                _indicesDirty = true;
                continue;
            }

            var localToWorld = parent.Transform.localToWorldMatrix;
            if (localToWorld.Equals(parent.LocalToWorld))
            {
                continue;
            }

            parent.LocalToWorld = localToWorld;
            for (var index = parent.FirstSlot; index != NoSlot; index = _slots[index].NextSlot)
            {
                ref var slot = ref _slots[index];
                var matrix = localToWorld * slot.LocalToParent;
                var instance = _instances[index];
                instance.LocalToWorld = matrix;
                instance.WorldToLocal = matrix.inverse;
                _instances[index] = instance;
                slot.Position = matrix.GetPosition();
                slot.Normal = matrix.MultiplyVector(Vector3.up).normalized;
            }
        }
    }

    private bool RebuildIndices()
    {
        _batches.Clear();
        var changed = false;
        var start = 0;
        for (var i = 0; i < _stateBatches.Count; i++)
        {
            var count = 0;
            for (var slot = 0; slot < _slots.Length; slot++)
            {
                if (_slots[slot].Active && _kinds[_slots[slot].KindIndex].BatchIndex == i)
                {
                    SetIndex(start + count, slot);
                    count++;
                }
            }

            var batch = _stateBatches[i];
            changed |= batch.SetRange(start, count);
            if (count > 0)
            {
                _batches.Add(batch);
            }

            start += count;
        }

        return changed;
    }

    private void SetIndex(int index, int slot)
    {
        var wordIndex = index >> 2;
        var word = _words[wordIndex];
        switch (index & 3)
        {
            case 0:
                word.x = (uint)slot;
                break;
            case 1:
                word.y = (uint)slot;
                break;
            case 2:
                word.z = (uint)slot;
                break;
            default:
                word.w = (uint)slot;
                break;
        }

        _words[wordIndex] = word;
        _indices.MarkChanged(wordIndex);
    }

    private readonly struct Kind(DynamicDecalDefinition definition, DecalData.InstanceData template, int batchIndex, RangeInt slots)
    {
        public readonly DecalData.InstanceData Template = template;
        public readonly int BatchIndex = batchIndex;
        public readonly RangeInt Slots = slots;
        public readonly float MinSide = definition.MinSide;
        public readonly float MaxSide = definition.MaxSide;
        public readonly float Depth = definition.Depth;
        public readonly int TileColumns = definition.TileColumns;
        public readonly int TileRows = definition.TileRows;
        public readonly bool RandomRotation = definition.RandomRotation;
    }

    private struct Slot
    {
        public Matrix4x4 LocalToParent;
        public Vector3 Position;
        public Vector3 Normal;
        public int KindIndex;
        public int ParentIndex;
        public int PreviousSlot;
        public int NextSlot;
        public int Stamp;
        public bool Active;
        public bool HasParent;
    }

    private struct Parent
    {
        public Transform Transform;
        public Matrix4x4 LocalToWorld;
        public int FirstSlot;
    }
}
